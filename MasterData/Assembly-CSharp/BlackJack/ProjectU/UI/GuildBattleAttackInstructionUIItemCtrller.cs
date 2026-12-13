using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackInstructionUIItemCtrller : UIControllerBase
{
	public Action<ulong, GameObject, PointerEventData, int> EventOnAttackInstructionClickDown;

	public Action<GameObject, PointerEventData> EventOnAttackInstructionDraging;

	public Action<GameObject, PointerEventData> EventOnAttackInstructionDragEnd;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./UnionBattleSymbolGroup/SymbolImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_symbolImage;

	[AutoBind("./UnionBattleSymbolGroup/StarParent", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_starParent;

	[AutoBind("./LowerGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_stateImg;

	[AutoBind("./LowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_defendTxt;

	[AutoBind("./LowerGroup/InstructionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_instructionStateCtrl;

	[AutoBind("./LowerGroup/InstructionGroup/LightState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lightStateCtrl;

	public ulong GuildId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EventTriggerDragListener.Get(m_instructionStateCtrl.gameObject).onDown = (GameObject arg, PointerEventData arg2) =>
		{
			if (EventOnAttackInstructionClickDown != null)
			{
				EventOnAttackInstructionClickDown(GuildId, arg, arg2, 0);
			}
		};
		EventTriggerDragListener.Get(m_instructionStateCtrl.gameObject).onDrag = (GameObject arg, PointerEventData arg2) =>
		{
			if (EventOnAttackInstructionDraging != null)
			{
				EventOnAttackInstructionDraging(arg, arg2);
			}
		};
		EventTriggerDragListener.Get(m_instructionStateCtrl.gameObject).onEndDrag = (GameObject arg, PointerEventData arg2) =>
		{
			if (EventOnAttackInstructionDragEnd != null)
			{
				EventOnAttackInstructionDragEnd(arg, arg2);
			}
		};
	}

	public void UpdateView(GuildBattleEntityGroupInfo.EntitySummary _1)
	{
		if (_1 != null)
		{
			GuildId = _1.GuildId;
			GuildBattleMainUIUtil.ShowGuildBattleGrade(m_starParent.gameObject, m_symbolImage, null, _1.GradeScore);
			m_titleTxt.text = _1.GuildInfo.GuildName;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCount);
			m_defendTxt.text = configDataConfigableConstInt - _1.DefFormationIndexBreakCount + "/" + configDataConfigableConstInt;
			int guildDefentRank = GuildBattleMainUIUtil.GetGuildDefentRank(_1.GuildId);
			m_stateCtrl.SetToUIStateExtra((guildDefentRank >= 3) ? "AlreadyBreached" : "Normal");
			m_stateImg.sprite = AssetUtility.GetSprite(GetShenjiCheIconPath(guildDefentRank));
			UpdateInstructionState(GuildBattleMainUIUtil.GetGuildAttackInstructionStateName(GuildBattleMainUIUtil.GetGuildAttackInstruction(_1.GuildId)));
		}
	}

	private string GetShenjiCheIconPath(int _1)
	{
		if (_1 > 1)
		{
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/shenjiche_02.png@shenjiche_03";
		}
		return "Assets/GameProject/RuntimeAssets/UI/UIImage/UnionBattleImage_ABS/shenjiche_02.png@shenjiche_02";
	}

	public void ShowHighLightState(bool _1)
	{
		m_lightStateCtrl.SetToUIStateExtra(_1 ? "HighLight" : "None");
	}

	public void UpdateInstructionState(string _1)
	{
		m_instructionStateCtrl.SetToUIStateExtra(_1);
	}
}
