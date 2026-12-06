using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;
using UnityEngine.U2D;

namespace GameLogic.UI;

public class UI_EclipseEntrance : UIBase
{
	private sealed class DepthLineView
	{
		public Transform Root;

		public UITexture Base;

		public UITexture Passed;

		public Vector3 DefaultLocalPosition;
	}

	private sealed class DepthMarkerView
	{
		public Transform Root;

		public UIComponent_EclipseDepthMarker Component;

		public Vector3 DefaultLocalPosition;
	}

	private const string DepthAxisTitle = "深度值";

	private const string DepthAxisAtlasName = "AtlasEclipseEntrance";

	private const string DepthAxisTextureFolder = "EclipseEntrance";

	private const string DepthLineBaseTexture = "pic_深度值线";

	private const string DepthLinePassedTexture = "pic_动效线2";

	private const string DepthMarkerPassedSprite = "pic_通关底";

	private const string DepthMarkerUnpassedSprite = "pic_未通关底";

	private const string DepthTierDividerSprite = "pic_深度值线横";

	private const int TierInterval = 60;

	private const int VisibleMarkerCount = 8;

	private const int MaxDepthLineSegmentCount = 2;

	private const int CurrentMarkerSlotFromTop = 6;

	private static readonly Color DepthPassedColor = GLMisc.Color(102, 119, 146);

	private static readonly Color DepthUnpassedColor = GLMisc.Color(193, 46, 46);

	private static readonly Color DepthCurrentColor = Color.white;

	private static readonly string[] TeamBuddyPaths = new string[4] { "UIContent/TeamNode/PortraitsNode/UIComponent_RogueBuddy1", "UIContent/TeamNode/PortraitsNode/UIComponent_RogueBuddy2", "UIContent/TeamNode/PortraitsNode/UIComponent_RogueBuddy3", "UIContent/TeamNode/PortraitsNode/UIComponent_RogueBuddy4" };

	private const string DepthAxisTitlePath = "UIContent/DepthNode/MainAxisNode/DepthAxisTitleRoot/labelDepthTitle";

	private const string DepthAxisLinePoolPath = "UIContent/DepthNode/MainAxisNode/LinePoolRoot";

	private const string DepthAxisMarkerPoolPath = "UIContent/DepthNode/MainAxisNode/MarkerPoolRoot";

	public UILabel uiLabel_buff;

	public UI2DSprite uiSprite_pollutionFill;

	public UI2DSprite uiSprite_pollutionGlow;

	public UICtrl_rewardItemListEclipse uiCtrl_reward;

	private const string BuffBgPath = "UIContent/CenterNode/BuffNode/spriteBuffBg";

	private const int BuffBgVerticalPadding = 14;

	private UI2DSprite _uiSprite_buffBg;

	private Ctrl_EclipseEntrance _ctrl;

	private float _lastPressTime;

	private UIComponent_RogueBuddy[] _resolvedTeamBuddies;

	private UILabel _uiLabel_depthAxisTitle;

	private Transform _depthAxisLinePoolRoot;

	private Transform _depthAxisMarkerPoolRoot;

	private DepthLineView[] _depthLineViews;

	private DepthMarkerView[] _depthMarkerViews;

	private SpriteAtlas _depthAxisAtlas;

	private int _firstEclipseDungeonId = -1;

	private int _lastEclipseDungeonId = -1;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EclipseEntrance>();
		RefreshView();
	}

	public override void RequestData()
	{
		base.RequestData();
		RefreshView();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		EclipseRuntime.ClearPrepareBattleRequest();
		RefreshView();
	}

	public void CB_EnterEclipse()
	{
		if (!(Time.realtimeSinceStartup - _lastPressTime <= 1f))
		{
			int currentDungeonId = EclipseRuntime.GetCurrentDungeonId();
			if (currentDungeonId > 0 && CheckEclipsePreLevelPassed(currentDungeonId))
			{
				Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(currentDungeonId, EnumDungeonType.Main);
				_ctrl.RequestPrepareBattle();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
				_lastPressTime = Time.realtimeSinceStartup;
			}
		}
	}

	private bool CheckEclipsePreLevelPassed(int dungeonId)
	{
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dungeonId, checkLegal: false);
		if (data == null || string.IsNullOrEmpty(data.preLevel))
		{
			return true;
		}
		DungeonDataManager dungeonDataManager = Singleton<DungeonDataManager>.Get();
		string[] array = data.preLevel.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && result > 0 && !dungeonDataManager.IsDungeonPassed(result))
			{
				GameData_Dungeon data2 = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(result, checkLegal: false);
				if (data2 != null)
				{
					CommonUI.ShowFloatText(string.Format(Localization.Get("Code_UI_FloatText__LevelPre"), data2.name));
				}
				return false;
			}
		}
		return true;
	}

	private void RefreshView()
	{
		int currentDepth = EclipseRuntime.GetCurrentDepth();
		EnsureEclipseDungeonRange();
		int num = ((_firstEclipseDungeonId <= 0 || _lastEclipseDungeonId < _firstEclipseDungeonId) ? 1 : (_lastEclipseDungeonId - _firstEclipseDungeonId + 1));
		float pollutionFill = Mathf.Clamp01((float)Mathf.Clamp(currentDepth, 0, num) / (float)num);
		SetTextIfNotNull(uiLabel_buff, GetCurrentEclipseBuffDesc());
		UpdateBuffBgSize();
		SetPollutionFill(pollutionFill);
		RefreshDepthAxis();
		RefreshTeamPortraits();
		RefreshRewards();
	}

	private void RefreshTeamPortraits()
	{
		UIComponent_RogueBuddy[] array = ResolveTeamBuddyComponents();
		if (array == null)
		{
			return;
		}
		int currentDungeonId = EclipseRuntime.GetCurrentDungeonId();
		Team team = ((currentDungeonId > 0) ? Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(currentDungeonId, setTeam: false) : null);
		if (team == null)
		{
			team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(0, setTeam: false);
		}
		for (int i = 0; i < array.Length; i++)
		{
			UIComponent_RogueBuddy uIComponent_RogueBuddy = array[i];
			if (!(uIComponent_RogueBuddy == null))
			{
				GameData_Character gameData_Character = ((team != null && team.Standings != null && i < team.Standings.Length) ? team.Standings[i] : null)?.BindChar?.Data;
				bool flag = gameData_Character != null;
				GLMisc.SetActive(uIComponent_RogueBuddy.gameObject, flag);
				if (flag)
				{
					uIComponent_RogueBuddy.RefreshData(gameData_Character, -1, 1);
				}
			}
		}
	}

	private void RefreshRewards()
	{
		if (uiCtrl_reward == null)
		{
			return;
		}
		int currentDungeonId = EclipseRuntime.GetCurrentDungeonId();
		if (currentDungeonId <= 0)
		{
			uiCtrl_reward.ClearComponent();
			return;
		}
		List<List<int>> currentEclipseRewards = GetCurrentEclipseRewards(currentDungeonId);
		if (currentEclipseRewards == null || currentEclipseRewards.Count <= 0)
		{
			uiCtrl_reward.ClearComponent();
			return;
		}
		bool gained = Singleton<DungeonDataManager>.Get().IsDungeonPassed(currentDungeonId);
		uiCtrl_reward.RefreshData(currentEclipseRewards, 1, gained);
	}

	private List<List<int>> GetCurrentEclipseRewards(int dungeonId)
	{
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dungeonId, checkLegal: false);
		if (data != null && !string.IsNullOrEmpty(data.firstRewardType))
		{
			return GLMisc.ParseMultiIntFromStr_noCache(data.firstRewardType);
		}
		GameData_DungeonDramaActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(dungeonId, checkLegal: false);
		if (data2 != null && !string.IsNullOrEmpty(data2.firstRewardType))
		{
			return GLMisc.ParseMultiIntFromStr_noCache(data2.firstRewardType);
		}
		GameData_DungeonGeneral data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(dungeonId, checkLegal: false);
		if (data3 != null && !string.IsNullOrEmpty(data3.firstRewardType))
		{
			return GLMisc.ParseMultiIntFromStr_noCache(data3.firstRewardType);
		}
		return null;
	}

	private UIComponent_RogueBuddy[] ResolveTeamBuddyComponents()
	{
		if (_resolvedTeamBuddies != null)
		{
			return _resolvedTeamBuddies;
		}
		UIComponent_RogueBuddy[] array = new UIComponent_RogueBuddy[TeamBuddyPaths.Length];
		bool flag = false;
		for (int i = 0; i < TeamBuddyPaths.Length; i++)
		{
			Transform transform = ((base.transform != null) ? base.transform.Find(TeamBuddyPaths[i]) : null);
			flag |= (array[i] = ((transform != null) ? transform.GetComponent<UIComponent_RogueBuddy>() : null)) != null;
		}
		_resolvedTeamBuddies = (flag ? array : null);
		return _resolvedTeamBuddies;
	}

	private void SetPollutionFill(float pollutionValue)
	{
		pollutionValue = Mathf.Clamp01(pollutionValue);
		if (uiSprite_pollutionFill != null)
		{
			uiSprite_pollutionFill.fillAmount = pollutionValue;
		}
		if (!(uiSprite_pollutionGlow == null) && !(uiSprite_pollutionFill == null))
		{
			Transform cachedTransform = uiSprite_pollutionFill.cachedTransform;
			Transform cachedTransform2 = uiSprite_pollutionGlow.cachedTransform;
			if (!(cachedTransform == null) && !(cachedTransform2 == null))
			{
				float x = cachedTransform.localPosition.x - (float)uiSprite_pollutionFill.width * 0.5f + (float)uiSprite_pollutionFill.width * pollutionValue;
				Vector3 localPosition = cachedTransform2.localPosition;
				localPosition.x = x;
				localPosition.y = cachedTransform.localPosition.y;
				cachedTransform2.localPosition = localPosition;
			}
		}
	}

	private string GetCurrentEclipseBuffDesc()
	{
		int currentDungeonId = EclipseRuntime.GetCurrentDungeonId();
		GameData_Dungeon gameData_Dungeon = ((currentDungeonId > 0) ? Singleton<DataHub>.Get().GetData<GameData_Dungeon>(currentDungeonId, checkLegal: false) : null);
		if (gameData_Dungeon == null)
		{
			return string.Format(Localization.Get("UI_Eclipse_CurrentBuffFmt"), Localization.Get("UI_Eclipse_BuffBlessing"));
		}
		List<string> list = new List<string>();
		CollectBuffGroupEffects(gameData_Dungeon.startBuffGroupPlayer, list);
		CollectBuffGroupEffects(gameData_Dungeon.startBuffGroupMonster, list);
		if (list.Count <= 0)
		{
			return string.Format(Localization.Get("UI_Eclipse_CurrentBuffFmt"), Localization.Get("UI_Eclipse_BuffBlessing"));
		}
		return string.Join("\n", list);
	}

	private void CollectBuffGroupEffects(string buffGroupStr, List<string> effects)
	{
		if (string.IsNullOrEmpty(buffGroupStr) || effects == null)
		{
			return;
		}
		string[] array = buffGroupStr.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				int.TryParse(array[i], out var result);
				GameData_BuffGroupEx data = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(result);
				if (data != null && !string.IsNullOrEmpty(data.groupEffect) && !effects.Contains(data.groupEffect))
				{
					effects.Add(data.groupEffect);
				}
			}
		}
	}

	private void RefreshDepthAxis()
	{
		EnsureDepthAxisResolved();
		SetTextIfNotNull(_uiLabel_depthAxisTitle, "深度值");
		if (_depthMarkerViews == null || _depthMarkerViews.Length == 0 || _depthLineViews == null)
		{
			return;
		}
		if (!TryGetDepthAxisData(out var currentDungeonId, out var passedDungeonId, out var totalDepthCount, out var currentDepthIndex))
		{
			SetDepthAxisActive(isActive: false);
			return;
		}
		SetDepthAxisActive(isActive: true);
		EnsureDepthAxisResources();
		int num = Mathf.Min(8, _depthMarkerViews.Length, totalDepthCount);
		int max = Mathf.Max(1, totalDepthCount - num + 1);
		int num2 = Mathf.Clamp(currentDepthIndex - 6, 1, max);
		for (int i = 0; i < _depthMarkerViews.Length; i++)
		{
			bool flag = i < num;
			SetActive(_depthMarkerViews[i]?.Root, flag);
			if (flag)
			{
				int depthIndex = num2 + i;
				RefreshMarkerView(_depthMarkerViews[i], depthIndex, currentDungeonId, passedDungeonId);
			}
		}
		RefreshContinuousLineViews(num2, num, currentDungeonId);
	}

	private void EnsureDepthAxisResolved()
	{
		if (_uiLabel_depthAxisTitle == null)
		{
			Transform transform = ((base.transform != null) ? base.transform.Find("UIContent/DepthNode/MainAxisNode/DepthAxisTitleRoot/labelDepthTitle") : null);
			_uiLabel_depthAxisTitle = ((transform != null) ? transform.GetComponent<UILabel>() : null);
		}
		if (_depthAxisLinePoolRoot == null)
		{
			_depthAxisLinePoolRoot = ((base.transform != null) ? base.transform.Find("UIContent/DepthNode/MainAxisNode/LinePoolRoot") : null);
		}
		if (_depthAxisMarkerPoolRoot == null)
		{
			_depthAxisMarkerPoolRoot = ((base.transform != null) ? base.transform.Find("UIContent/DepthNode/MainAxisNode/MarkerPoolRoot") : null);
		}
		if (_depthLineViews == null && _depthAxisLinePoolRoot != null)
		{
			List<DepthLineView> list = new List<DepthLineView>();
			for (int i = 0; i < _depthAxisLinePoolRoot.childCount; i++)
			{
				Transform child = _depthAxisLinePoolRoot.GetChild(i);
				if (!(child == null) && child.name.StartsWith("Line"))
				{
					list.Add(new DepthLineView
					{
						Root = child,
						Base = child.Find("spriteLineBase")?.GetComponent<UITexture>(),
						Passed = child.Find("spriteLinePassed")?.GetComponent<UITexture>(),
						DefaultLocalPosition = child.localPosition
					});
				}
			}
			list.Sort((DepthLineView a, DepthLineView b) => b.DefaultLocalPosition.y.CompareTo(a.DefaultLocalPosition.y));
			_depthLineViews = list.ToArray();
		}
		if (_depthMarkerViews != null || !(_depthAxisMarkerPoolRoot != null))
		{
			return;
		}
		List<DepthMarkerView> list2 = new List<DepthMarkerView>();
		for (int num = 0; num < _depthAxisMarkerPoolRoot.childCount; num++)
		{
			Transform child2 = _depthAxisMarkerPoolRoot.GetChild(num);
			if (!(child2 == null) && child2.name.StartsWith("MarkerItem"))
			{
				list2.Add(new DepthMarkerView
				{
					Root = child2,
					Component = child2.GetComponent<UIComponent_EclipseDepthMarker>(),
					DefaultLocalPosition = child2.localPosition
				});
			}
		}
		list2.Sort((DepthMarkerView a, DepthMarkerView b) => b.DefaultLocalPosition.y.CompareTo(a.DefaultLocalPosition.y));
		_depthMarkerViews = list2.ToArray();
	}

	private bool TryGetDepthAxisData(out int currentDungeonId, out int passedDungeonId, out int totalDepthCount, out int currentDepthIndex)
	{
		currentDungeonId = 0;
		passedDungeonId = 0;
		totalDepthCount = 0;
		currentDepthIndex = 0;
		if (!Singleton<DungeonDataManager>.Valid())
		{
			return false;
		}
		EnsureEclipseDungeonRange();
		if (_firstEclipseDungeonId <= 0 || _lastEclipseDungeonId < _firstEclipseDungeonId)
		{
			return false;
		}
		DungeonDataManager dungeonDataManager = Singleton<DungeonDataManager>.Get();
		currentDungeonId = dungeonDataManager.GetCurrentEclipseDungeonId();
		passedDungeonId = dungeonDataManager.EclipsePassedDungeonId;
		totalDepthCount = _lastEclipseDungeonId - _firstEclipseDungeonId + 1;
		if (currentDungeonId <= 0)
		{
			currentDungeonId = _firstEclipseDungeonId;
		}
		currentDepthIndex = Mathf.Clamp(currentDungeonId - _firstEclipseDungeonId + 1, 1, totalDepthCount);
		return true;
	}

	private void EnsureEclipseDungeonRange()
	{
		if (_firstEclipseDungeonId > 0 && _lastEclipseDungeonId >= _firstEclipseDungeonId)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Dungeon> dataList);
		if (dataList == null || dataList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_Dungeon gameData_Dungeon = dataList.get_Item(i);
			if (gameData_Dungeon != null && gameData_Dungeon.IsEclipseDungeon)
			{
				if (_firstEclipseDungeonId <= 0 || gameData_Dungeon.ID < _firstEclipseDungeonId)
				{
					_firstEclipseDungeonId = gameData_Dungeon.ID;
				}
				if (_lastEclipseDungeonId <= 0 || gameData_Dungeon.ID > _lastEclipseDungeonId)
				{
					_lastEclipseDungeonId = gameData_Dungeon.ID;
				}
			}
		}
	}

	private void EnsureDepthAxisResources()
	{
		if (_depthAxisAtlas == null)
		{
			_depthAxisAtlas = UIAtlasMgr.LoadAtlas("AtlasEclipseEntrance");
		}
	}

	private void RefreshMarkerView(DepthMarkerView view, int depthIndex, int currentDungeonId, int passedDungeonId)
	{
		if (view != null && !(view.Root == null))
		{
			RestoreLocalTransform(view.Root, view.DefaultLocalPosition);
			int dungeonIdByDepthIndex = GetDungeonIdByDepthIndex(depthIndex);
			bool flag = dungeonIdByDepthIndex == currentDungeonId;
			bool flag2 = passedDungeonId >= dungeonIdByDepthIndex;
			bool isTier = depthIndex % 60 == 0;
			Color textColor;
			if (flag)
			{
				textColor = DepthCurrentColor;
			}
			else
			{
				textColor = (flag2 ? DepthPassedColor : DepthUnpassedColor);
			}
			EnumEclipseDepthMarkerState markerState = GetMarkerState(isTier, flag2);
			view.Component?.Refresh(markerState, GetAxisSprite(flag2 ? "pic_通关底" : "pic_未通关底"), GetAxisSprite("pic_深度值线横"), $"阶层{depthIndex / 60}", GetDepthMetersText(depthIndex), textColor);
		}
	}

	private void RefreshContinuousLineViews(int startDepthIndex, int visibleMarkerCount, int currentDungeonId)
	{
		int num = ((_depthLineViews != null) ? Mathf.Min(2, _depthLineViews.Length) : 0);
		for (int i = 0; i < _depthLineViews.Length; i++)
		{
			SetActive(_depthLineViews[i]?.Root, i < num);
		}
		if (num <= 0)
		{
			return;
		}
		int markerSpacing = GetMarkerSpacing();
		if (markerSpacing <= 0)
		{
			for (int j = 0; j < num; j++)
			{
				DepthLineView depthLineView = _depthLineViews[j];
				if (depthLineView != null)
				{
					RestoreLocalTransform(depthLineView.Root, depthLineView.DefaultLocalPosition);
					RefreshLineSegmentFill(depthLineView, 0f);
				}
			}
			return;
		}
		int dungeonIdByDepthIndex = GetDungeonIdByDepthIndex(startDepthIndex);
		int max = Mathf.Max(visibleMarkerCount - 1, 0);
		int num2 = Mathf.Clamp(currentDungeonId - dungeonIdByDepthIndex, 0, max);
		float num3 = GetTopMarkerAxisY() - (float)(num2 * markerSpacing);
		int num4 = Mathf.Max(0, startDepthIndex - 1) * markerSpacing;
		DepthLineView depthLineView2 = _depthLineViews[0];
		int lineSegmentHeight = GetLineSegmentHeight(depthLineView2);
		float num5 = ((lineSegmentHeight > 0) ? ((float)(num4 % lineSegmentHeight)) : 0f);
		float num6 = ((depthLineView2 != null) ? GetLineAxisY(depthLineView2.DefaultLocalPosition.y) : 0f);
		for (int k = 0; k < num; k++)
		{
			DepthLineView depthLineView3 = _depthLineViews[k];
			if (depthLineView3 != null)
			{
				float num7 = num6 + num5 - (float)(k * lineSegmentHeight);
				SetLineAxisPosition(depthLineView3.Root, num7);
				float num8 = num7 - (float)lineSegmentHeight * 0.5f;
				float num9 = ((lineSegmentHeight > 0) ? Mathf.Clamp01((num3 - num8) / (float)lineSegmentHeight) : 0f);
				float passedFillAmount = 1f - num9;
				RefreshLineSegmentFill(depthLineView3, passedFillAmount);
			}
		}
	}

	private void RefreshLineSegmentFill(DepthLineView view, float passedFillAmount)
	{
		if (view != null && !(view.Root == null))
		{
			int lineSegmentHeight = GetLineSegmentHeight(view);
			if (view.Base != null)
			{
				view.Base.height = lineSegmentHeight;
				view.Base.fillDirection = UIBasicSprite.FillDirection.Vertical;
				view.Base.fillAmount = 1f - passedFillAmount;
				view.Base.invert = false;
			}
			if (view.Passed != null)
			{
				view.Passed.height = lineSegmentHeight;
				view.Passed.fillDirection = UIBasicSprite.FillDirection.Vertical;
				view.Passed.fillAmount = passedFillAmount;
				view.Passed.invert = true;
			}
		}
	}

	private EnumEclipseDepthMarkerState GetMarkerState(bool isTier, bool isPassed)
	{
		if (isTier)
		{
			if (!isPassed)
			{
				return EnumEclipseDepthMarkerState.TierUnpassed;
			}
			return EnumEclipseDepthMarkerState.TierPassed;
		}
		if (!isPassed)
		{
			return EnumEclipseDepthMarkerState.NormalUnpassed;
		}
		return EnumEclipseDepthMarkerState.NormalPassed;
	}

	private Sprite GetAxisSprite(string spriteName)
	{
		if (!(_depthAxisAtlas != null))
		{
			return null;
		}
		return _depthAxisAtlas.GetSprite(spriteName);
	}

	private int GetDungeonIdByDepthIndex(int depthIndex)
	{
		return _firstEclipseDungeonId + depthIndex - 1;
	}

	private string GetDepthMetersText(int depthIndex)
	{
		return string.Format(Localization.Get("UI_Eclipse_DepthCurrentFmt"), depthIndex * 10);
	}

	private void SetDepthAxisActive(bool isActive)
	{
		SetActive(_uiLabel_depthAxisTitle, isActive);
		SetActive(_depthAxisLinePoolRoot, isActive);
		SetActive(_depthAxisMarkerPoolRoot, isActive);
	}

	private void RestoreLocalTransform(Transform target, Vector3 localPosition)
	{
		if (!(target == null))
		{
			target.localPosition = localPosition;
			target.localScale = Vector3.one;
		}
	}

	private void SetLineAxisPosition(Transform target, float axisPosY)
	{
		if (!(target == null))
		{
			Vector3 localPosition = target.localPosition;
			localPosition.y = axisPosY - GetLinePoolAxisOffsetY();
			target.localPosition = localPosition;
			target.localScale = Vector3.one;
		}
	}

	private float GetTopMarkerAxisY()
	{
		if (_depthMarkerViews == null || _depthMarkerViews.Length == 0)
		{
			return 0f;
		}
		return GetMarkerPoolAxisOffsetY() + _depthMarkerViews[0].DefaultLocalPosition.y;
	}

	private float GetLineAxisY(float childLocalY)
	{
		return GetLinePoolAxisOffsetY() + childLocalY;
	}

	private float GetLinePoolAxisOffsetY()
	{
		if (!(_depthAxisLinePoolRoot != null))
		{
			return 0f;
		}
		return _depthAxisLinePoolRoot.localPosition.y;
	}

	private float GetMarkerPoolAxisOffsetY()
	{
		if (!(_depthAxisMarkerPoolRoot != null))
		{
			return 0f;
		}
		return _depthAxisMarkerPoolRoot.localPosition.y;
	}

	private int GetMarkerSpacing()
	{
		if (_depthMarkerViews == null || _depthMarkerViews.Length < 2)
		{
			return 0;
		}
		return Mathf.RoundToInt(Mathf.Abs(_depthMarkerViews[1].DefaultLocalPosition.y - _depthMarkerViews[0].DefaultLocalPosition.y));
	}

	private int GetLineSegmentHeight(DepthLineView view)
	{
		int textureHeight = GetTextureHeight(view?.Base?.mainTexture);
		int textureHeight2 = GetTextureHeight(view?.Passed?.mainTexture);
		return Mathf.Max(b: Mathf.Max((view?.Base != null) ? view.Base.height : 0, (view?.Passed != null) ? view.Passed.height : 0), a: Mathf.Max(textureHeight, textureHeight2));
	}

	private int GetTextureHeight(Texture texture)
	{
		if (!(texture != null))
		{
			return 0;
		}
		return texture.height;
	}

	private void SetActive(Component component, bool isActive)
	{
		if (component != null)
		{
			component.gameObject.SetActive(isActive);
		}
	}

	private void SetActive(Transform target, bool isActive)
	{
		if (target != null)
		{
			target.gameObject.SetActive(isActive);
		}
	}

	private void SetTextIfNotNull(UILabel label, string text)
	{
		if (label != null)
		{
			GLMisc.SetText(label, text);
		}
	}

	private void EnsureBuffBgResolved()
	{
		if (_uiSprite_buffBg == null)
		{
			Transform transform = ((base.transform != null) ? base.transform.Find("UIContent/CenterNode/BuffNode/spriteBuffBg") : null);
			_uiSprite_buffBg = ((transform != null) ? transform.GetComponent<UI2DSprite>() : null);
		}
	}

	private void UpdateBuffBgSize()
	{
		if (!(uiLabel_buff == null))
		{
			EnsureBuffBgResolved();
			if (!(_uiSprite_buffBg == null))
			{
				uiLabel_buff.ProcessText();
				int height = Mathf.Max(uiLabel_buff.height + 14, 50);
				_uiSprite_buffBg.height = height;
			}
		}
	}
}
