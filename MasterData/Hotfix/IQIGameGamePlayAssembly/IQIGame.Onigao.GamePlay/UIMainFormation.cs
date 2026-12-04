using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMainFormation : UIBaseWindow
{
	public struct HeroHeadData
	{
		public string headIcon;

		public bool isCaptain;

		public bool isBench;

		public int formId;

		public int heroCid;

		public HeroAttrs attrs;
	}

	public struct HeroAttrs
	{
		public int hp;

		public int maxHp;

		public int sp;

		public int maxSp;
	}

	protected class UIB_UIMainFormation
	{
		public GameObject heroUnit { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("heroUnit", out var value);
			heroUnit = value;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMainFormation",
		layer = EUILayer.Main,
		businessType = 1
	};

	private ListScrollAdapter<UIN_MainFormationHeroHead> forms;

	private List<HeroHeadData> _heroHeadDatas = new List<HeroHeadData>();

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIMainFormation ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMainFormation();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		forms = InitListScroll<UIN_MainFormationHeroHead>(ui.heroUnit, OnRefreshHeroUnit);
	}

	protected override void OnShow(UIBaseData data)
	{
		Refresh();
	}

	protected override void OnHide()
	{
		_heroHeadDatas.Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<FormationData>(MsgEventType.FormationChanged, OnFormationChanged);
		uiMsgDispatcher.AddListener(MsgEventType.FormationDefaultFomrIdChanged, OnCurFormationIndexChanged);
		uiMsgDispatcher.AddListener(MsgEventType.Level_FormationChange, OnLevelFormationChanged);
		uiMsgDispatcher.AddListener<int, LevelHeroPOD, int>(MsgEventType.Level_LeaderChanged, OnLevelLeaderChanged);
		uiMsgDispatcher.AddListener(MsgEventType.Level_UpdateHeroHpSp, OnLevelUpdateHeroHpSp);
		uiMsgDispatcher.AddListener(MsgEventType.Level_OccupationControlDefaultUI, OnOccupationChanged);
	}

	protected override void OnDispose()
	{
	}

	private void Refresh()
	{
		Dictionary<int, HeroAttrs> dictionary = DictionaryPool<int, HeroAttrs>.Get();
		if (Singleton<GameplayAreaManager>.Instance.curSceneArea.areaType == GameplayAreaType.Level)
		{
			foreach (DynLevelHero formationHero in Singleton<LevelPlayModule>.Instance.levelPlay.levelPlayer.formationHeroes)
			{
				dictionary.Add(value: new HeroAttrs
				{
					hp = formationHero.hp,
					maxHp = formationHero.maxHp,
					sp = formationHero.sp,
					maxSp = formationHero.maxSp
				}, key: formationHero.cid);
			}
		}
		RefreshHeroHeadData(dictionary);
		DictionaryPool<int, HeroAttrs>.Put(dictionary);
		forms.RefillCells(_heroHeadDatas.Count);
	}

	private void RefreshHeroHeadData(Dictionary<int, HeroAttrs> cidAttrMap)
	{
		FormationData defaultFormationData = GameDataCenter.PlayerData.formation.defaultFormationData;
		_heroHeadDatas.Clear();
		foreach (FormationHeroData value in defaultFormationData.heroes.Values)
		{
			if (value.cid != 0)
			{
				HeroHeadData item = new HeroHeadData
				{
					heroCid = value.cid,
					headIcon = value.heroData.cfgSkin.LittleStoryHeadIcon_fullPath,
					isCaptain = (value.isRegularHeroPos && value.isCaptain),
					isBench = !value.isRegularHeroPos,
					formId = defaultFormationData.formId,
					attrs = cidAttrMap.GetValueOrDefault(value.cid)
				};
				_heroHeadDatas.Add(item);
			}
		}
	}

	private void OnRefreshHeroUnit(UIN_MainFormationHeroHead item, int index)
	{
		item.Show(_heroHeadDatas.get_Item(index));
	}

	private void OnFormationChanged(FormationData formationData)
	{
		OnFormationChanged();
	}

	private void OnCurFormationIndexChanged()
	{
		OnFormationChanged();
	}

	private void OnFormationChanged()
	{
		if (Singleton<GameplayAreaManager>.Instance.curSceneArea.areaType != GameplayAreaType.Level)
		{
			Refresh();
		}
	}

	private void OnLevelFormationChanged()
	{
		Refresh();
	}

	private void OnLevelLeaderChanged(int heroEntityId, LevelHeroPOD leaderHeroPOD, int dirEulerInt)
	{
		Refresh();
	}

	private void OnLevelUpdateHeroHpSp()
	{
		Refresh();
	}

	private void OnOccupationChanged()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			HideCanvas(Singleton<LevelPlayModule>.Instance.levelPlay.occupationAffectUI == LevelOccupationAffectUI.ForbiddenInteractAndHide, 1);
		}
	}
}
