using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationUIController : UIControllerBase
{
	private List<int> m_charList;

	private List<int> m_selectedCharIdList;

	private const string ItemPoolName = "Item";

	private List<ActorSign> m_actorSignList = new List<ActorSign>
	{
		ActorSign.ActorSign_Ice,
		ActorSign.ActorSign_Fire,
		ActorSign.ActorSign_Electricity,
		ActorSign.ActorSign_Light,
		ActorSign.ActorSign_Shadow,
		ActorSign.ActorSign_Dusk,
		ActorSign.ActorSign_God,
		ActorSign.ActorSign_Demon
	};

	private List<CareerType> m_careerTypeList = new List<CareerType>
	{
		CareerType.CareerType_Guard,
		CareerType.CareerType_Swordsman,
		CareerType.CareerType_Warlock,
		CareerType.CareerType_Assassin,
		CareerType.CareerType_Rogue,
		CareerType.CareerType_Physician,
		CareerType.CareerType_Melee,
		CareerType.CareerType_Rider
	};

	private BotGameFormationNameGroupUIController m_nameGroupCtrl;

	private List<BotGameFormationEnumItemUIController> m_actorSignCtrlList = new List<BotGameFormationEnumItemUIController>();

	private List<BotGameFormationEnumItemUIController> m_careerTypeCtrlList = new List<BotGameFormationEnumItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/LowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_countStateCtrl;

	[AutoBind("./Root/LowerGroup/DownGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_scrollView;

	[AutoBind("./Root/LowerGroup/DownGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/LowerGroup/TopGroup/ShuXiangGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_actorSignRoot;

	[AutoBind("./Root/LowerGroup/TopGroup/JobGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_careerTypeRoot;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/LowerGroup/PaiXvButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameRoot;

	[AutoBind("./Root/PanelTitle/Bg1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Root/LowerGroup/DownGroup/OldWorld", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_gameModeTagObj;

	[AutoBind("./Root/LowerGroup/DownGroup/OldWorld/ExplainButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_oldWorldBtn;

	public event Action<int> EventOnHeroItemClick;

	public event Action<int> EventOnHeroItemCheckButtonClick;

	public event Action<ActorSign> EventOnActorSignItemClick;

	public event Action<CareerType> EventOnCareerTypeItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), m_scrollView.transform);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(gameObject);
		GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		m_easyObjectPool.GetPoolInfoByName("Item").prefab = gameObject;
		gameObject.SetActiveSafely(_1: false);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		int num = 0;
		m_actorSignCtrlList.Clear();
		foreach (GameObject child in m_actorSignRoot.GetChildren())
		{
			if (num >= m_actorSignList.Count)
			{
				child.SetActiveSafely(_1: false);
				break;
			}
			child.SetActiveSafely(_1: true);
			BotGameFormationEnumItemUIController botGameFormationEnumItemUIController = GameObjectUtility.AddControllerToGameObject<BotGameFormationEnumItemUIController>(child);
			botGameFormationEnumItemUIController.Init((int)m_actorSignList.get_Item(num));
			botGameFormationEnumItemUIController.EventOnItemClick += OnActorSignItemClick;
			m_actorSignCtrlList.Add(botGameFormationEnumItemUIController);
			num++;
		}
		num = 0;
		m_careerTypeCtrlList.Clear();
		foreach (GameObject child2 in m_careerTypeRoot.GetChildren())
		{
			if (num >= m_careerTypeList.Count)
			{
				child2.SetActiveSafely(_1: false);
				break;
			}
			child2.SetActiveSafely(_1: true);
			BotGameFormationEnumItemUIController botGameFormationEnumItemUIController2 = GameObjectUtility.AddControllerToGameObject<BotGameFormationEnumItemUIController>(child2);
			botGameFormationEnumItemUIController2.Init((int)m_careerTypeList.get_Item(num));
			botGameFormationEnumItemUIController2.EventOnItemClick += OnCareerTypeItemClick;
			m_careerTypeCtrlList.Add(botGameFormationEnumItemUIController2);
			num++;
		}
		m_nameGroupCtrl = BotGameFormationNameGroupUIController.CreatePrefab(m_nameRoot.transform);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("Item" != _1))
		{
			CharacterListItemUIController component = _1.GetComponent<CharacterListItemUIController>();
			component.BindFields();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
			component.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(component.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnHeroItemClick));
			component.EventOnCheckBtnClick = (Action<CharacterListItemUIController>)Delegate.Combine(component.EventOnCheckBtnClick, new Action<CharacterListItemUIController>(OnHeroItemCheckButtonClick));
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(ActorSign _1, CareerType _1, List<int> _1, List<int> _1, bool _1)
	{
		m_charList = _1;
		m_selectedCharIdList = _1;
		foreach (BotGameFormationEnumItemUIController actorSignCtrl in m_actorSignCtrlList)
		{
			actorSignCtrl.UpdateItem((int)_1);
		}
		foreach (BotGameFormationEnumItemUIController careerTypeCtrl in m_careerTypeCtrlList)
		{
			careerTypeCtrl.UpdateItem((int)_1);
		}
		if (_1)
		{
			m_scrollView.totalCount = _1.Count;
			m_scrollView.RefillCells();
		}
		else
		{
			m_scrollView.RefillCells(m_scrollView.StartItemIndex, _1: false);
		}
		m_nameGroupCtrl.UpdatePanel(m_selectedCharIdList);
		m_countStateCtrl.SetToUIStateExtra((_1.Count > 0) ? "Normal" : "None");
		if (m_gameModeTagObj != null)
		{
			bool flag = BotGameUtility.IsOldWorldMode(GameStaticVar.gamePlayer._0024wfD().EntryId);
			m_gameModeTagObj.SetActiveSafely(flag && _1.Count == 0);
		}
	}

	public void UpdateTime()
	{
		DateTime dateTime = GameStaticVar.gamePlayer._0024wfD()._0024sfb();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (dateTime > currServerTime)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(dateTime - currServerTime));
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleStageEndTip));
		}
	}

	protected virtual void OnItemNeedFill(UIControllerBase _1)
	{
		CharacterListItemUIController characterListItemUIController = _1 as CharacterListItemUIController;
		if (!(characterListItemUIController == null))
		{
			int valueSafely = m_charList.GetValueSafely(characterListItemUIController.ItemIndex(), 0);
			if (valueSafely > 0)
			{
				CharacterShowInfo characterShowInfo = new CharacterShowInfo(GameStaticVar.gamePlayer._0024ahD(valueSafely) as StaticActor);
				characterListItemUIController.Initialize(characterShowInfo, 0, CharacterListItemUIController.CharacterListItemType.MonterRiver);
				characterListItemUIController.SetCheckBtnActive(_1: true);
				characterListItemUIController.SetSelect(m_selectedCharIdList.Contains(valueSafely));
			}
		}
	}

	private void OnHeroItemClick(CharacterListItemUIController _1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(_1.ShowInfo.m_confInfo.ID);
		}
	}

	private void OnHeroItemCheckButtonClick(CharacterListItemUIController _1)
	{
		if (EventOnHeroItemCheckButtonClick != null)
		{
			EventOnHeroItemCheckButtonClick(_1.ShowInfo.m_confInfo.ID);
		}
	}

	private void OnActorSignItemClick(int _1)
	{
		if (EventOnActorSignItemClick != null)
		{
			EventOnActorSignItemClick((ActorSign)_1);
		}
	}

	private void OnCareerTypeItemClick(int _1)
	{
		if (EventOnCareerTypeItemClick != null)
		{
			EventOnCareerTypeItemClick((CareerType)_1);
		}
	}
}
