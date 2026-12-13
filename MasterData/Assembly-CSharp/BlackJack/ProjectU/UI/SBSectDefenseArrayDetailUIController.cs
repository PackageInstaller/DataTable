using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseArrayDetailUIController : UIControllerBase
{
	public Action<bool, SBSectCityDefenceSimpleInfo> ActionOnEnterOrCancel;

	private const string m_pointExceedValue = "<color=#C01F1FFF><size=52>{0}</size></color><size=40>/{1}</size>";

	private const string m_pointNormalValue = "<size=40>{0}/{1}</size>";

	private bool m_importSatisfy;

	private SBSectCityDefenceSimpleInfo m_simpleDefenseInfo;

	private GameObjectPool<DefenseHeroItemUICtrl> m_defenseHeroItemPool = new GameObjectPool<DefenseHeroItemUICtrl>();

	private GameObjectPool<DefenseOrganItemUICtrl> m_defenseFacilitiesItemPool = new GameObjectPool<DefenseOrganItemUICtrl>();

	private Dictionary<SBSectAttackDefenseUtility.SBSectOwnerCharOrganState, string> m_charStateNameMapping = new Dictionary<SBSectAttackDefenseUtility.SBSectOwnerCharOrganState, string>
	{
		{
			SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.Ok,
			"Normal"
		},
		{
			SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.NotGet,
			"Dark"
		},
		{
			SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.Occupy,
			"Grey"
		},
		{
			SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.NotSatisfy,
			"Grey"
		}
	};

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Detail/ArrayingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_enterBtn;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/HeroScrollView/Viewport/Content/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defenseHeroItemRoot;

	[AutoBind("./Detail/HeroScrollView/Viewport/Content/HeroGroup/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defenseHeroItemProto;

	[AutoBind("./Detail/HeroScrollView/Viewport/Content/OrganGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defenseFacilitiesItemRoot;

	[AutoBind("./Detail/HeroScrollView/Viewport/Content/OrganGroup/OrganItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defenseFacilitiesItemProto;

	[AutoBind("./Detail/PointGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_organCostText;

	[AutoBind("./Detail/PointGroup01/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroCountText;

	[AutoBind("./Detail/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_satisfyState;

	[AutoBind("./Detail/TextGroup/ContentText/ScrollView/Viewport/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroNotSatisfy;

	[AutoBind("./Detail/TextGroup/ContentText/ScrollView/Viewport/Content/TextGroup01", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organNotSatisfy;

	[AutoBind("./Detail/TextGroup/ContentText/ScrollView/Viewport/Content/TextGroup02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countNotSatisfy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_enterBtn.AddClickListener(OnEnterBtnClick);
		m_cancelBtn.AddClickListener(OnCancelBtnClick);
		m_bgBtn.AddClickListener(OnCancelBtnClick);
		m_defenseHeroItemPool.Setup(m_defenseHeroItemProto, m_defenseHeroItemRoot);
		m_defenseHeroItemProto.SetActiveSafely(_1: false);
		m_defenseFacilitiesItemPool.Setup(m_defenseFacilitiesItemProto, m_defenseFacilitiesItemRoot);
		m_defenseFacilitiesItemProto.SetActiveSafely(_1: false);
	}

	public void Show(int _1, int _1, SBSectDefenceInfo4Export _1)
	{
		m_importSatisfy = false;
		m_defenseHeroItemPool.Deactive();
		m_defenseFacilitiesItemPool.Deactive();
		ConfigDataSelfBuildSectCityLevelInfo cityLevelInfo = ConfigDataSelfBuildSectCityLevelInfo.GetCityLevelInfo(_1, _1);
		if (cityLevelInfo == null || _1 == null)
		{
			Debug.LogError("myCityCfg == null");
			m_heroCountText.SetActiveSafely(_1: false);
			m_organCostText.SetActiveSafely(_1: false);
			m_mainState.SetToUIStateExtra("Show");
			return;
		}
		m_heroCountText.SetActiveSafely(_1: true);
		m_organCostText.SetActiveSafely(_1: true);
		m_simpleDefenseInfo = new SBSectCityDefenceSimpleInfo
		{
			Id = _1.CityId,
			Strategy = _1.StrategyId,
			BattleAssistId = _1.BattleAssistId,
			CharSimpleInfos = new List<SBSectDefenceCharSimpleInfo>(),
			OrganSimpleInfos = new List<SBSectDefenceOrganSimpleInfo>()
		};
		Dictionary<int, int> defenseCityCharMapping = SBSectAttackDefenseUtility.GetDefenseCityCharMapping();
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		int num = 0;
		if (_1.CharExportInfos != null)
		{
			num = _1.CharExportInfos.Count;
			foreach (SBSectDenfenseCharInfo4Export charExportInfo in _1.CharExportInfos)
			{
				SBSectDefenceCharSimpleInfo item = new SBSectDefenceCharSimpleInfo
				{
					CharId = charExportInfo.CharId,
					Position = charExportInfo.Position,
					ActionValue = charExportInfo.ActionValue,
					AiTacticId = charExportInfo.TacticId
				};
				m_simpleDefenseInfo.CharSimpleInfos.Add(item);
				SBSectAttackDefenseUtility.SBSectOwnerCharOrganState myCharState = SBSectAttackDefenseUtility.GetMyCharState(_1, charExportInfo, defenseCityCharMapping);
				if (myCharState == SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.NotGet || myCharState == SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.Occupy)
				{
					flag = false;
				}
				m_charStateNameMapping.TryGetValue(myCharState, out var value);
				m_defenseHeroItemPool.Allocate().SetInfo(_1: false, charExportInfo.CharId, charExportInfo.Level, charExportInfo.Star, value);
			}
			if (num > cityLevelInfo.MaxActor)
			{
				flag3 = false;
				m_heroCountText.SetTextSafely($"<color=#C01F1FFF><size=52>{num}</size></color><size=40>/{cityLevelInfo.MaxActor}</size>");
			}
			else
			{
				m_heroCountText.SetTextSafely($"<size=40>{num}/{cityLevelInfo.MaxActor}</size>");
			}
		}
		int num2 = 0;
		if (_1.OrganExportInfos != null)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (SBSectDenfenseOrganInfo4Export organExportInfo in _1.OrganExportInfos)
			{
				SBSectDefenceOrganSimpleInfo item2 = new SBSectDefenceOrganSimpleInfo
				{
					Id = organExportInfo.Id,
					Position = organExportInfo.Position
				};
				m_simpleDefenseInfo.OrganSimpleInfos.Add(item2);
				if (dictionary.ContainsKey(organExportInfo.Id))
				{
					dictionary.get_Item(organExportInfo.Id)++;
				}
				else
				{
					dictionary.Add(organExportInfo.Id, 1);
				}
				ConfigDataSelfBuildSectOrganInfo configDataSelfBuildSectOrganInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(organExportInfo.Id);
				num2 += configDataSelfBuildSectOrganInfo.Cost;
			}
			foreach (KeyValuePair<int, int> item3 in dictionary)
			{
				DefenseOrganItemUICtrl defenseOrganItemUICtrl = m_defenseFacilitiesItemPool.Allocate();
				SBSectOrganInfo sBSectOrganInfo = GameStaticVar.gamePlayer._0024lXD(item3.Key);
				int num3 = 1;
				string text = m_charStateNameMapping.get_Item(SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.Ok);
				if (sBSectOrganInfo != null)
				{
					num3 = sBSectOrganInfo.Level;
					if (GameStaticVar.gamePlayer._0024kXD(item3.Key) < item3.Value)
					{
						text = m_charStateNameMapping.get_Item(SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.NotSatisfy);
						flag3 = false;
					}
				}
				else
				{
					text = m_charStateNameMapping.get_Item(SBSectAttackDefenseUtility.SBSectOwnerCharOrganState.NotGet);
					flag2 = false;
				}
				defenseOrganItemUICtrl.SetInfo(item3.Key, num3, item3.Value, text);
			}
		}
		if (num2 > cityLevelInfo.MaxOrganCost)
		{
			flag3 = false;
			m_organCostText.SetTextSafely($"<color=#C01F1FFF><size=52>{num2}</size></color><size=40>/{cityLevelInfo.MaxOrganCost}</size>");
		}
		else
		{
			m_organCostText.SetTextSafely($"<size=40>{num2}/{cityLevelInfo.MaxOrganCost}</size>");
		}
		m_importSatisfy = flag & flag2 & flag3;
		if (m_importSatisfy)
		{
			m_satisfyState.SetToUIStateExtra("Yes");
		}
		else
		{
			m_heroNotSatisfy.SetActiveSafely(!flag);
			m_organNotSatisfy.SetActiveSafely(!flag2);
			m_countNotSatisfy.SetActiveSafely(!flag3);
			m_satisfyState.SetToUIStateExtra("No");
		}
		m_mainState.SetToUIStateExtra("Show");
	}

	public void Close(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnEnterBtnClick()
	{
		if (!m_importSatisfy)
		{
			MessageBox.Show(StringTableId.StringTableId_SBSectImportNotSatisfyTip.GetString(), () =>
			{
				if (ActionOnEnterOrCancel != null)
				{
					ActionOnEnterOrCancel(arg1: true, m_simpleDefenseInfo);
				}
			}, null);
		}
		else if (ActionOnEnterOrCancel != null)
		{
			ActionOnEnterOrCancel(arg1: true, m_simpleDefenseInfo);
		}
	}

	private void OnCancelBtnClick()
	{
		if (ActionOnEnterOrCancel != null)
		{
			ActionOnEnterOrCancel(arg1: false, m_simpleDefenseInfo);
		}
	}
}
