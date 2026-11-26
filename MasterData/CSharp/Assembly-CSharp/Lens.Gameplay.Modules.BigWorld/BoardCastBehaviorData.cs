using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BoardCastBehaviorData : SkillBehaviorData
{
	[Serializable]
	public struct SetBehaviorTreeInfo
	{
		public enum EValueType
		{
			Int,
			Float,
			Bool
		}

		public EValueType valueType;

		public float floatValue;

		public int intValue;

		public bool boolValue;

		public string blackBoardName;
	}

	public enum BoardCastType
	{
		[Description("所有物件")]
		Item,
		[Description("发给本体")]
		Self,
		[Description("发送给施法者的宠物")]
		Pet,
		[Description("发送给当前副本")]
		Dungeon
	}

	public BoardCastType boardCastType;

	public EBoardCastEventType eventType;

	public int eventID;

	public int value;

	public bool boolValue;

	public string stringValue;

	public SetBehaviorTreeInfo setBehaviorTreeInfo;

	public override Type runtimeType => typeof(BoardCastBehavior);

	public override bool runOnRemote => true;
}
