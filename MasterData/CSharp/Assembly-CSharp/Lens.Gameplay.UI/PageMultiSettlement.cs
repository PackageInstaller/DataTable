using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class PageMultiSettlement : Page
{
	private const string C_TIME = "{0}:{1}:{2}";

	private List<int> m_PlayerIdList = new List<int>();

	private List<int> m_ClothingIdList = new List<int>();

	private List<MultiTeamData> m_MultiTeamDataList = new List<MultiTeamData>();

	private List<Vector3> m_PlayerPositionList = new List<Vector3>
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(0.5f, 0f, 0f),
		new Vector3(-0.5f, 0f, 0f)
	};

	private TimerComponent m_TimerComponent;

	private ModuleMultiUIScene m_ModuleMultiUIScene = new ModuleMultiUIScene();

	private float m_CurrentTime;

	private TableComponent<CellIconBag> tableCellIconBag;

	private List<CommonItem> m_rewards = new List<CommonItem>();

	private uint[] m_like_player_ids;

	private LSlider m_Slider;

	private LImage m_ImgRank;

	private LText m_TxtRank;

	private LText m_TxtRankBg;

	private CellTaskCondition m_CellTaskCondition_01;

	private CellTaskCondition m_CellTaskCondition_02;

	private CellTaskCondition m_CellTaskCondition_03;

	private LList m_RewardList;

	private ModuleMultiLike m_ModuleMultiLike_01;

	private ModuleMultiLike m_ModuleMultiLike_02;

	private ModuleMultiLike m_ModuleMultiLike_03;

	private ModuleMultiRank m_ModuleMultiRank_01;

	private ModuleMultiRank m_ModuleMultiRank_02;

	private ModuleMultiRank m_ModuleMultiRank_03;

	private LTextMeshProUGUI m_TxtUseTime;

	private LTextMeshProUGUI m_TxtCloseTime;

	private ModuleBtn m_BtnClose;

	private GameObject m_GoRight;

	private List<CellTaskCondition> m_CellTaskConditions = new List<CellTaskCondition>();

	private List<ModuleMultiLike> m_ModuleMultiLikes = new List<ModuleMultiLike>();

	private List<ModuleMultiRank> m_ModuleMultiRanks = new List<ModuleMultiRank>();

	private MultiTeamStore m_MultiTeamStore => StoreManager.GetStore<MultiTeamStore>();

	public override void Created()
	{
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamLikeChange, LikeChangeCallback);
		InitStaticUI();
		InitStaticModule();
		m_TimerComponent = AddComponent<TimerComponent>();
		tableCellIconBag = AddComponent<TableComponent<CellIconBag>>();
		LList rewardList = m_RewardList;
		rewardList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(rewardList.onAddHandler, new Action<GameObject, int, bool>(OnAddRewardItem));
		m_PlayerIdList.Clear();
		m_ClothingIdList.Clear();
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			m_MultiTeamStore.GetAllTeamData(ref value);
			foreach (MultTeamNumData item2 in value)
			{
				m_PlayerIdList.Add(item2.MainHeroPos);
				int item = (item2.TryGetHeroById(item2.MainHeroPos, out var data) ? data.ClothingId : item2.MainHeroPos);
				m_ClothingIdList.Add(item);
			}
			m_MultiTeamDataList.Clear();
			for (int i = 0; i < m_PlayerIdList.Count; i++)
			{
				if (i < m_PlayerPositionList.Count)
				{
					m_MultiTeamDataList.Add(new MultiTeamData
					{
						HeroData = new MultiTeamNumberData
						{
							ID = m_PlayerIdList.get_Item(i),
							ClothingId = m_ClothingIdList.get_Item(i),
							Position = m_PlayerPositionList.get_Item(i)
						}
					});
				}
			}
			m_ModuleMultiUIScene = AddModule<ModuleMultiUIScene>(this);
			m_ModuleMultiUIScene.InitAndLoad("Program/UIScene/pre_chaluluhouse_night_ui_01.prefab", m_MultiTeamDataList, () =>
			{
				RefreshRankPos();
				RefreshLikePos();
			});
			m_like_player_ids = new uint[m_PlayerIdList.Count];
			int i2;
			for (i2 = 0; i2 < m_PlayerIdList.Count; i2++)
			{
				if (i2 >= m_ModuleMultiLikes.Count)
				{
					continue;
				}
				m_ModuleMultiLikes.get_Item(i2).SetOnClick((bool like) =>
				{
					if (like)
					{
						m_like_player_ids[i2] = (uint)m_PlayerIdList.get_Item(i2);
					}
					else
					{
						m_like_player_ids[i2] = 0u;
					}
					m_MultiTeamStore.ReqTeamLike(m_like_player_ids);
				});
			}
			RefreshUI();
		}
	}

	public override void Destroy()
	{
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamLikeChange, LikeChangeCallback);
		m_TimerComponent.RemoveTimer("settlement_close_timer");
		ClearStaticModule();
		ClearStaticUI();
		base.Destroy();
	}

	private void RefreshUI()
	{
		ulong mvp = m_MultiTeamStore.GetMvp();
		float score = m_MultiTeamStore.GetScore(mvp);
		RefreshPt(score);
		RefreshUseTime(30f);
		RefreshCloseTime(30f);
		RefreshAllRank(m_PlayerIdList);
		RefreshLikes();
	}

	private void RefreshPt(float pt)
	{
		SetSlidedValue(pt / 200f);
		SetRankText(pt.ToString());
	}

	private void RefreshCondition(List<CellTaskConditionData> conditions)
	{
		for (int i = 0; i < conditions.Count; i++)
		{
			if (i < conditions.Count)
			{
				m_CellTaskConditions.get_Item(i).RefreshView(conditions.get_Item(i).Condition, conditions.get_Item(i).IsFinished);
			}
		}
	}

	private void RefreshReward(List<CommonItem> rewards)
	{
		m_rewards = rewards;
		m_RewardList.totalCount = rewards.Count;
		m_RewardList.ReloadData();
	}

	private void RefreshUseTime(float time)
	{
		SetUserTimeText(time.ToString());
	}

	private void RefreshCloseTime(float time)
	{
		m_CurrentTime = time;
		SetCloseTimeText(time.ToString());
		m_TimerComponent.AddTimer("settlement_close_timer", (float t) =>
		{
			m_CurrentTime--;
			SetCloseTimeText(m_CurrentTime.ToString());
			if (m_CurrentTime <= 0f)
			{
				UIManager.Close("PageMultiSettlement");
			}
		}, 1f);
	}

	private void RefreshAllRank(List<int> playerIdList)
	{
		for (int i = 0; i < playerIdList.Count; i++)
		{
			if (i < m_ModuleMultiRanks.Count)
			{
				m_MultiTeamStore.GetScore((ulong)playerIdList.get_Item(i));
			}
		}
	}

	public void RefreshRankPos()
	{
		for (int i = 0; i < m_ModuleMultiRanks.Count; i++)
		{
			if (i < m_PlayerIdList.Count)
			{
				m_ModuleMultiRanks.get_Item(i).SetVisible(visible: true);
				if (m_ModuleMultiUIScene.TryGetHeroGameObject(m_PlayerIdList.get_Item(i), out var _) && i >= m_ModuleMultiRanks.Count)
				{
				}
			}
			else
			{
				m_ModuleMultiRanks.get_Item(i).SetVisible(visible: false);
			}
		}
	}

	private void RefreshLikes()
	{
		for (int i = 0; i < m_PlayerIdList.Count; i++)
		{
			bool isLiked = m_MultiTeamStore.TryGetIsLike(m_PlayerIdList.get_Item(i));
			if (i < m_ModuleMultiLikes.Count)
			{
				m_ModuleMultiLikes.get_Item(i).Refresh(isLiked);
			}
		}
	}

	public void RefreshLikePos()
	{
		for (int i = 0; i < m_ModuleMultiLikes.Count; i++)
		{
			if (i < m_PlayerIdList.Count)
			{
				m_ModuleMultiLikes.get_Item(i).SetVisible(visible: true);
				if (m_ModuleMultiUIScene.TryGetHeroGameObject(m_PlayerIdList.get_Item(i), out var _) && i >= m_ModuleMultiLikes.Count)
				{
				}
			}
			else
			{
				m_ModuleMultiLikes.get_Item(i).SetVisible(visible: false);
			}
		}
	}

	private void WorldPositionToScreenPosition(Vector3 worldPos, out Vector2 screenPos)
	{
		screenPos = Vector2.zero;
		Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(worldPos);
		RectTransform component = m_GoRight.GetComponent<RectTransform>();
		bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle(component, vector, CameraManager.uiCamera, out var localPoint);
		component.InverseTransformPoint(worldPos);
		if (flag)
		{
			screenPos = localPoint;
		}
	}

	private void OnAddRewardItem(GameObject obj, int index, bool isAnim)
	{
		CellIconBag cellIconBag = tableCellIconBag.Spawn(obj, index);
		int itemType = (int)m_rewards.get_Item(index).itemType;
		int itemId = (int)m_rewards.get_Item(index).itemId;
		int itemNum = (int)m_rewards.get_Item(index).itemNum;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", itemNum);
		cellIconBag.scriptObject.DoAction("setGeneralContent", itemType, itemId, luaTable);
		luaTable.Dispose();
	}

	private void LikeChangeCallback(EMultiTeamEvents id, VarList varList)
	{
		RefreshLikes();
	}

	private void InitStaticUI()
	{
		m_Slider = bind.GetComponent<LSlider>("l_Slider");
		m_ImgRank = bind.GetComponent<LImage>("img_rank");
		m_TxtRank = bind.GetComponent<LText>("txt_pt");
		m_TxtRankBg = bind.GetComponent<LText>("txt_pt_bg");
		m_RewardList = bind.GetComponent<LList>("Content");
		m_TxtUseTime = bind.GetComponent<LTextMeshProUGUI>("txt_useTime");
		m_TxtCloseTime = bind.GetComponent<LTextMeshProUGUI>("txt_closeTime");
		m_BtnClose = AddModule<ModuleBtn, GameObject>(this, bind.GetComponent<RectTransform>("moduleSolidBtnMiddle")?.gameObject);
		m_GoRight = bind.GetComponent<RectTransform>("go_right")?.gameObject;
		if (m_GoRight == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found RectTransform name: go_Right");
		}
		if (m_Slider == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found LSlider name: l_Slider");
		}
		if (m_ImgRank == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found LImage name: img_Rank");
		}
		if (m_TxtRank == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found LText name: txt_pt");
		}
		if (m_TxtRankBg == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found LText name: txt_pt_bg");
		}
		if (m_RewardList == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found LList name: Content");
		}
		if (m_TxtUseTime == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found LTextMeshProUGUI name: txt_useTime");
		}
		if (m_TxtCloseTime == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found LTextMeshProUGUI name: txt_closeTime");
		}
		if (m_BtnClose == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found ModuleBtn name: moduleSolidBtnMiddle");
		}
	}

	private void ClearStaticUI()
	{
		m_Slider = null;
		m_ImgRank = null;
		m_TxtRank = null;
		m_TxtRankBg = null;
		m_RewardList = null;
		m_TxtUseTime = null;
		m_TxtCloseTime = null;
		m_BtnClose = null;
	}

	private void InitStaticModule()
	{
		m_CellTaskCondition_01 = AddModule<CellTaskCondition, GameObject>(this, bind.GetComponent<RectTransform>("CellTaskCondition_01")?.gameObject);
		m_CellTaskCondition_02 = AddModule<CellTaskCondition, GameObject>(this, bind.GetComponent<RectTransform>("CellTaskCondition_02")?.gameObject);
		m_CellTaskCondition_03 = AddModule<CellTaskCondition, GameObject>(this, bind.GetComponent<RectTransform>("CellTaskCondition_03")?.gameObject);
		if (m_CellTaskCondition_01 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found CellTaskCondition name: CellTaskCondition_01");
		}
		if (m_CellTaskCondition_02 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found CellTaskCondition name: CellTaskCondition_02");
		}
		if (m_CellTaskCondition_03 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found CellTaskCondition name: CellTaskCondition_03");
		}
		m_CellTaskConditions.Add(m_CellTaskCondition_01);
		m_CellTaskConditions.Add(m_CellTaskCondition_02);
		m_CellTaskConditions.Add(m_CellTaskCondition_03);
		m_ModuleMultiLike_01 = AddModule<ModuleMultiLike, GameObject>(this, bind.GetComponent<RectTransform>("ModuleMultiLike_01")?.gameObject);
		m_ModuleMultiLike_02 = AddModule<ModuleMultiLike, GameObject>(this, bind.GetComponent<RectTransform>("ModuleMultiLike_02")?.gameObject);
		m_ModuleMultiLike_03 = AddModule<ModuleMultiLike, GameObject>(this, bind.GetComponent<RectTransform>("ModuleMultiLike_03")?.gameObject);
		if (m_ModuleMultiLike_01 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found ModuleMultiLike name: ModuleMultiLike_01");
		}
		if (m_ModuleMultiLike_02 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found ModuleMultiLike name: ModuleMultiLike_02");
		}
		if (m_ModuleMultiLike_03 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found ModuleMultiLike name: ModuleMultiLike_03");
		}
		m_ModuleMultiLikes.Add(m_ModuleMultiLike_01);
		m_ModuleMultiLikes.Add(m_ModuleMultiLike_02);
		m_ModuleMultiLikes.Add(m_ModuleMultiLike_03);
		m_ModuleMultiRank_01 = AddModule<ModuleMultiRank, GameObject>(this, bind.GetComponent<RectTransform>("ModuleMultiRank_01")?.gameObject);
		m_ModuleMultiRank_02 = AddModule<ModuleMultiRank, GameObject>(this, bind.GetComponent<RectTransform>("ModuleMultiRank_02")?.gameObject);
		m_ModuleMultiRank_03 = AddModule<ModuleMultiRank, GameObject>(this, bind.GetComponent<RectTransform>("ModuleMultiRank_03")?.gameObject);
		if (m_ModuleMultiRank_01 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found ModuleMultiRank name: ModuleMultiRank_01");
		}
		if (m_ModuleMultiRank_02 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found ModuleMultiRank name: ModuleMultiRank_02");
		}
		if (m_ModuleMultiRank_03 == null)
		{
			MJLog.LogError("UI PageMultiSettlement not found ModuleMultiRank name: ModuleMultiRank_03");
		}
		m_ModuleMultiRanks.Add(m_ModuleMultiRank_01);
		m_ModuleMultiRanks.Add(m_ModuleMultiRank_02);
		m_ModuleMultiRanks.Add(m_ModuleMultiRank_03);
	}

	private void ClearStaticModule()
	{
		foreach (CellTaskCondition cellTaskCondition in m_CellTaskConditions)
		{
			cellTaskCondition.Destroy();
		}
		m_CellTaskConditions.Clear();
		foreach (ModuleMultiLike moduleMultiLike in m_ModuleMultiLikes)
		{
			moduleMultiLike.Destroy();
		}
		m_ModuleMultiLikes.Clear();
		foreach (ModuleMultiRank moduleMultiRank in m_ModuleMultiRanks)
		{
			moduleMultiRank.Destroy();
		}
		m_ModuleMultiRanks.Clear();
	}

	private void SetSlidedValue(float value)
	{
		if (m_Slider != null)
		{
			m_Slider.value = value;
		}
	}

	private void SetRankImage(string icon)
	{
		m_ImgRank?.LoadSprite(icon);
	}

	private void SetRankText(string text)
	{
		m_TxtRank.text = text;
		m_TxtRankBg.text = text;
	}

	private void SetUserTimeText(string text)
	{
		m_TxtUseTime?.SetText(text);
	}

	private void SetCloseTimeText(string text)
	{
		m_TxtCloseTime?.SetText(text);
	}
}
