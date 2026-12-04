namespace behaviac;

public static class bt_Battle_monster_20514001
{
	public static bool build_behavior_tree(BehaviorTree bt)
	{
		bt.SetClassNameString("BehaviorTree");
		bt.SetId(-1);
		bt.SetName("Battle/monster_20514001");
		bt.IsFSM = false;
		Sequence sequence = new Sequence();
		sequence.SetClassNameString("Sequence");
		sequence.SetId(1);
		bt.AddChild(sequence);
		IfElse ifElse = new IfElse();
		ifElse.SetClassNameString("IfElse");
		ifElse.SetId(0);
		sequence.AddChild(ifElse);
		Condition_bt_Battle_monster_20514001_node4 condition_bt_Battle_monster_20514001_node = new Condition_bt_Battle_monster_20514001_node4();
		condition_bt_Battle_monster_20514001_node.SetClassNameString("Condition");
		condition_bt_Battle_monster_20514001_node.SetId(4);
		ifElse.AddChild(condition_bt_Battle_monster_20514001_node);
		ifElse.SetHasEvents(ifElse.HasEvents() | condition_bt_Battle_monster_20514001_node.HasEvents());
		Action_bt_Battle_monster_20514001_node6 action_bt_Battle_monster_20514001_node = new Action_bt_Battle_monster_20514001_node6();
		action_bt_Battle_monster_20514001_node.SetClassNameString("Action");
		action_bt_Battle_monster_20514001_node.SetId(6);
		ifElse.AddChild(action_bt_Battle_monster_20514001_node);
		ifElse.SetHasEvents(ifElse.HasEvents() | action_bt_Battle_monster_20514001_node.HasEvents());
		IfElse ifElse2 = new IfElse();
		ifElse2.SetClassNameString("IfElse");
		ifElse2.SetId(5);
		ifElse.AddChild(ifElse2);
		Condition_bt_Battle_monster_20514001_node7 condition_bt_Battle_monster_20514001_node2 = new Condition_bt_Battle_monster_20514001_node7();
		condition_bt_Battle_monster_20514001_node2.SetClassNameString("Condition");
		condition_bt_Battle_monster_20514001_node2.SetId(7);
		ifElse2.AddChild(condition_bt_Battle_monster_20514001_node2);
		ifElse2.SetHasEvents(ifElse2.HasEvents() | condition_bt_Battle_monster_20514001_node2.HasEvents());
		Action_bt_Battle_monster_20514001_node8 action_bt_Battle_monster_20514001_node2 = new Action_bt_Battle_monster_20514001_node8();
		action_bt_Battle_monster_20514001_node2.SetClassNameString("Action");
		action_bt_Battle_monster_20514001_node2.SetId(8);
		ifElse2.AddChild(action_bt_Battle_monster_20514001_node2);
		ifElse2.SetHasEvents(ifElse2.HasEvents() | action_bt_Battle_monster_20514001_node2.HasEvents());
		Noop noop = new Noop();
		noop.SetClassNameString("Noop");
		noop.SetId(9);
		ifElse2.AddChild(noop);
		ifElse2.SetHasEvents(ifElse2.HasEvents() | noop.HasEvents());
		ifElse.SetHasEvents(ifElse.HasEvents() | ifElse2.HasEvents());
		sequence.SetHasEvents(sequence.HasEvents() | ifElse.HasEvents());
		IfElse ifElse3 = new IfElse();
		ifElse3.SetClassNameString("IfElse");
		ifElse3.SetId(10);
		sequence.AddChild(ifElse3);
		Condition_bt_Battle_monster_20514001_node11 condition_bt_Battle_monster_20514001_node3 = new Condition_bt_Battle_monster_20514001_node11();
		condition_bt_Battle_monster_20514001_node3.SetClassNameString("Condition");
		condition_bt_Battle_monster_20514001_node3.SetId(11);
		ifElse3.AddChild(condition_bt_Battle_monster_20514001_node3);
		ifElse3.SetHasEvents(ifElse3.HasEvents() | condition_bt_Battle_monster_20514001_node3.HasEvents());
		Action_bt_Battle_monster_20514001_node12 action_bt_Battle_monster_20514001_node3 = new Action_bt_Battle_monster_20514001_node12();
		action_bt_Battle_monster_20514001_node3.SetClassNameString("Action");
		action_bt_Battle_monster_20514001_node3.SetId(12);
		ifElse3.AddChild(action_bt_Battle_monster_20514001_node3);
		ifElse3.SetHasEvents(ifElse3.HasEvents() | action_bt_Battle_monster_20514001_node3.HasEvents());
		Noop noop2 = new Noop();
		noop2.SetClassNameString("Noop");
		noop2.SetId(13);
		ifElse3.AddChild(noop2);
		ifElse3.SetHasEvents(ifElse3.HasEvents() | noop2.HasEvents());
		sequence.SetHasEvents(sequence.HasEvents() | ifElse3.HasEvents());
		bt.SetHasEvents(bt.HasEvents() | sequence.HasEvents());
		return true;
	}
}
