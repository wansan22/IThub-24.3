"""Ваши проверки. Сначала рассчитайте ожидания по требованиям, затем пишите код."""

from copy import deepcopy
import unittest

from mediapolka import issue, new_state, return_loan


class StudentTests(unittest.TestCase):
    def test_r2_boundary_three_is_allowed(self):
        state = new_state()
        result = issue(state, "mic", " 3 ")

        self.assertTrue(result["ok"])
        self.assertEqual(result["message"], "Выдано")
        self.assertEqual(state["stock"]["mic"], 0)
        self.assertEqual(state["stock"]["tripod"], 1)
        self.assertEqual(state["stock"]["light"], 0)
        self.assertEqual(state["next_id"], 2)
        self.assertEqual(len(state["loans"]), 1)
        self.assertEqual(state["loans"][0]["quantity"], 3)
        self.assertEqual(state["loans"][0]["status"], "issued")

    def test_r2_invalid_input_keeps_state_and_next_id(self):
        state = new_state()
        before = deepcopy(state)

        for bad in ("", "0", "4", "-1", "1.5", "abc"):
            result = issue(state, "mic", bad)
            self.assertFalse(result["ok"])
            self.assertEqual(result["message"], "Введите целое количество от 1 до 3")
            self.assertEqual(state, before)

    def test_r3_insufficient_stock_for_quantity_above_available(self):
        state = new_state()
        before = deepcopy(state)

        result = issue(state, "tripod", "2")

        self.assertFalse(result["ok"])
        self.assertEqual(result["message"], "Недостаточно оборудования")
        self.assertEqual(state, before)

    def test_r4_loan_ids_increment_and_rejected_issue_does_not_consume_id(self):
        state = new_state()

        r1 = issue(state, "mic", "1")
        self.assertTrue(r1["ok"])
        self.assertEqual(r1["loan_id"], 1)

        r_fail = issue(state, "light", "1")
        self.assertFalse(r_fail["ok"])
        self.assertEqual(state["next_id"], 2)

        r2 = issue(state, "tripod", "1")
        self.assertTrue(r2["ok"])
        self.assertEqual(r2["loan_id"], 2)
        self.assertEqual(state["next_id"], 3)

    def test_r5_return_restores_stock_and_keeps_single_record(self):
        state = new_state()
        loan_id = issue(state, "mic", "2")["loan_id"]

        returned = return_loan(state, loan_id)

        self.assertTrue(returned["ok"])
        self.assertEqual(returned["message"], "Возвращено")
        self.assertEqual(state["stock"]["mic"], 3)
        self.assertEqual(state["stock"]["tripod"], 1)
        self.assertEqual(state["stock"]["light"], 0)
        self.assertEqual(len(state["loans"]), 1)
        self.assertEqual(state["loans"][0]["status"], "returned")

    def test_r6_double_return_rejected_without_changing_state(self):
        state = new_state()
        loan_id = issue(state, "mic", "2")["loan_id"]
        self.assertTrue(return_loan(state, loan_id)["ok"])

        before = deepcopy(state)
        second_return = return_loan(state, loan_id)

        self.assertFalse(second_return["ok"])
        self.assertEqual(second_return["message"], "Уже возвращено")
        self.assertEqual(state, before)

    def test_r1_r6_unknown_id_and_state_isolation(self):
        state_a = new_state()
        state_b = new_state()
        self.assertEqual(state_a, state_b)

        before_a = deepcopy(state_a)
        unknown = return_loan(state_a, 999)
        self.assertFalse(unknown["ok"])
        self.assertEqual(unknown["message"], "Выдача не найдена")
        self.assertEqual(state_a, before_a)

        issue(state_a, "mic", "1")
        self.assertEqual(state_b["stock"], {"mic": 3, "tripod": 1, "light": 0})
        self.assertEqual(state_b["loans"], [])