using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RotaryTableMainUIController : UIControllerBase
{
	public Action EventOnCurrencyChange;

	public Action ActionOnRewardPanelClose;

	public bool m_skipAnim;

	[SerializeField]
	private bool m_isPlaying;

	private bool m_isRewardGroupShow;

	private float m_progressStartHeight = 32f;

	private float m_progressItemHeight0 = 107.51f;

	private float m_progressItemHeight1 = 153.45f;

	private const int Total_Cell = 20;

	public int m_toAnimCell;

	public int m_currAnimCell;

	public float diceResultShowTime = 1.2f;

	public float actorTransEffectTime = 1f;

	public float jumpTime = 0.4f;

	public float jumpOutProportion = 0.2f;

	private SkeletonGraphic m_diceGraphic;

	private Spine.AnimationState m_diceAnimState;

	private SkeletonGraphic m_actorGraphic;

	private Spine.AnimationState m_actorAnimState;

	private int[] m_actorRotation = new int[4] { -1, 1, 1, -1 };

	private RotaryTableCellUIController[] m_cellUIList = new RotaryTableCellUIController[20];

	private List<RotaryTableProgressItemUIController> m_progressItemUIList = new List<RotaryTableProgressItemUIController>();

	private List<RotaryTableProgressItemData> m_progressItemDataList = new List<RotaryTableProgressItemData>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Detail/TenTimesButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tenBtn;

	[AutoBind("./Detail/OneTimeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_oneBtn;

	[AutoBind("./Detail/RewardRecordButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recordBtn;

	[AutoBind("./Detail/TreasureButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exchangeBtn;

	[AutoBind("./Detail/OneTimeButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_oneBtnCostIcon;

	[AutoBind("./Detail/OneTimeButton/IconImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_oneBtnCostValueTxt;

	[AutoBind("./Detail/OneTimeButton/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneBtnTitleObj;

	[AutoBind("./Detail/OneTimeButton/TitleOver", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneBtnOverObj;

	[AutoBind("./Detail/OneTimeButton/Free", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneBtnFreeObj;

	[AutoBind("./Detail/OneTimeButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_oneBtnRedPointObj;

	[AutoBind("./Detail/TenTimesButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tenBtnCostIcon;

	[AutoBind("./Detail/TenTimesButton/IconImage/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tenBtnCostValueTxt;

	[AutoBind("./Detail/TenTimesButton/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tenBtnTitleObj;

	[AutoBind("./Detail/TenTimesButton/TitleOver", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tenBtnOverObj;

	[AutoBind("./Detail/TenTimesButton/Free", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tenBtnFreeObj;

	[AutoBind("./RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardGroupStateCtrl;

	[AutoBind("./RewardGroup/ArrowButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_arrowBtn;

	[AutoBind("./RewardGroup/ArrowButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_arrowBtnRedPointObj;

	[AutoBind("./RewardGroup/Detail/BGs/NowPoint/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cycleTxt;

	[AutoBind("./RewardGroup/Detail/ProgressBarNum", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_progressBar;

	[AutoBind("./RewardGroup/Detail/Items", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rewardItemRoot;

	[AutoBind("./RewardGroup/Detail/Items/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemPrefab;

	[AutoBind("./RewardGroup/Detail/BGs", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rewardItemTxtRoot;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_tableRoot;

	[AutoBind("./Detail/ItemGroup/BigItemDummy_YellowBack/BigItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yellowBackCell;

	[AutoBind("./Detail/ItemGroup/BigItemDummy_YellowFront/BigItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yellowFrontCell;

	[AutoBind("./Detail/ItemGroup/BigItemDummy_GreenRight/BigItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_greenRightCell;

	[AutoBind("./Detail/ItemGroup/BigItemDummy_GreenLeft/BigItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_greenLeftCell;

	[AutoBind("./Detail/ItemGroup/LittleItemDummy1/ItemLittle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tableCellPrefab;

	[AutoBind("./Detail/CatRoot", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_actorRoot;

	[AutoBind("./Fx_Move", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_actorTransmitEffectStateCtrl;

	[AutoBind("./Fx_Move/Fx", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_actorTransmitEffectObj;

	[AutoBind("./Detail/DiceRoot", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_diceRoot;

	[AutoBind("./SelectedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_diceEffectStateCtrl;

	[AutoBind("./SelectedGroup/TextGroup/TextGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_diceEffectYellowImg1;

	[AutoBind("./SelectedGroup/TextGroup/TextGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_diceEffectYellowImg2;

	[AutoBind("./SelectedGroup/TextGroup/TextGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_diceEffectYellowImg3;

	[AutoBind("./SelectedGroup/TextGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_diceEffectYellowImg4;

	[AutoBind("./CacheImageGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cacheImgRoot;

	[AutoBind("./CacheImageGroup/Font1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cacheImg1;

	[AutoBind("./CacheImageGroup/Font2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cacheImg2;

	[AutoBind("./CacheImageGroup/Font3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cacheImg3;

	[AutoBind("./CacheImageGroup/Font4", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cacheImg4;

	[AutoBind("./CacheImageGroup/Font5", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cacheImg5;

	[AutoBind("./CacheImageGroup/Font6", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cacheImg6;

	[AutoBind("./BG/TextGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_luckyTxt;

	[AutoBind("./BG/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_luckyAnimator;

	[AutoBind("./BG/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public UnityEngine.Animation m_luckyAnimation;

	public AnimationClip m_luckyProgressClip;

	[AutoBind("./Detail/TextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeTxt;

	[AutoBind("./Detail/TextGroup/TimeTextReward", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTimeTxt;

	public bool isPlaying => m_isPlaying;

	private void OnEnable()
	{
		StopAllCoroutines();
		m_isPlaying = false;
		m_actorRoot.SetActiveSafely(p2: true);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_arrowBtn", OnArrowBtnClick);
		SetButtonClickListener("m_oneBtn", OnOneBtnClick);
		SetButtonClickListener("m_tenBtn", OnTenBtnClick);
		InitLuckyProgress();
		InitRewardProgressBar();
		CreateTable();
		CreateDiceAndActor();
	}

	public override void Clear()
	{
		base.Clear();
		if ((bool)m_diceGraphic)
		{
			m_diceGraphic.Clear();
			m_diceGraphic = null;
			m_diceAnimState = null;
		}
		if ((bool)m_actorGraphic)
		{
			m_actorGraphic.Clear();
			m_actorGraphic = null;
			m_actorAnimState = null;
		}
	}

	public UIProcess GetUIProcess(bool p1)
	{
		m_actorTransmitEffectObj.SetActiveSafely(p2: true);
		m_actorTransmitEffectStateCtrl.transform.localPosition = new Vector3(0f, 3000f, 0f);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void SetRewardGroupShow(bool p1, bool p2 = false)
	{
		m_isRewardGroupShow = p1;
		m_rewardGroupStateCtrl.SetToUIStateExtra(p1 ? "In" : "Out", p2, p3: false);
	}

	public void RefreshView()
	{
		RefreshActivityTime();
		RefreshRewardProgress();
		RefreshPlayBtn();
		RefreshLuckyProgress();
		SetActorPos(GetCurrentCell());
		PlayDiceIdle();
		PlayActorIdle();
	}

	private void OnArrowBtnClick(UIControllerBase p1)
	{
		SetRewardGroupShow(!m_isRewardGroupShow);
	}

	private void OnEventReqGetCycleReward(int p1)
	{
		new RotaryTableRoundRewardReqNetTask(RotaryTableUtils.GetActivityId(), p1).Send((RotaryTableRoundRewardReqNetTask rotaryTableRoundRewardReqNetTask) =>
		{
			if (rotaryTableRoundRewardReqNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(rotaryTableRoundRewardReqNetTask.rewardItems);
				RefreshRewardProgress();
				if (EventOnCurrencyChange != null)
				{
					EventOnCurrencyChange();
				}
			}
		});
	}

	private void OnOneBtnClick(UIControllerBase p1)
	{
		if (CheckCanPlay(p1: false))
		{
			SendRollMsg(p1: false);
		}
	}

	private void OnTenBtnClick(UIControllerBase p1)
	{
		if (CheckCanPlay(p1: true))
		{
			SendRollMsg(p1: true);
		}
	}

	private bool CheckCanPlay(bool p1)
	{
		if (m_isPlaying)
		{
			return false;
		}
		if (!RotaryTableUtils.IsFuncOpen())
		{
			return false;
		}
		if (!RotaryTableUtils.IsActivityInOperation())
		{
			return false;
		}
		long num = GameStaticVar.gamePlayer._0024ckD(CurrencyType.CurrencyType_Crystal);
		if (p1)
		{
			long p2 = GetTenPrice();
			if (!GameStaticVar.gamePlayer._0024RkD(CurrencyType.CurrencyType_Crystal, p2))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CatDiceCrystalNotEnough);
				return false;
			}
		}
		else if (((GameStaticVar.gamePlayer._0024dRD() <= 0) ? GetOnePrice() : 0) > num)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CatDiceCrystalNotEnough);
			return false;
		}
		return true;
	}

	private void SendRollMsg(bool p1)
	{
		int from = GetCurrentCell();
		new RotaryTableDiceRollReqNetTask(RotaryTableUtils.GetActivityId(), p1).Send((RotaryTableDiceRollReqNetTask rotaryTableDiceRollReqNetTask) =>
		{
			if (rotaryTableDiceRollReqNetTask.Result == 0)
			{
				int p2 = ((rotaryTableDiceRollReqNetTask.stopSlot < from) ? (rotaryTableDiceRollReqNetTask.stopSlot + 20) : rotaryTableDiceRollReqNetTask.stopSlot);
				List<BagItem> rewards = rotaryTableDiceRollReqNetTask.rewardItems;
				if (m_skipAnim)
				{
					SetActorPos(rotaryTableDiceRollReqNetTask.stopSlot);
					OnPlayAnimEnd(rewards);
				}
				else
				{
					RefreshLuckyProgress();
					Play(rotaryTableDiceRollReqNetTask.rollNum, rotaryTableDiceRollReqNetTask.isLucky, from, p2, rotaryTableDiceRollReqNetTask.isTen, () =>
					{
						OnPlayAnimEnd(rewards);
					});
				}
			}
		});
	}

	private void OnPlayAnimEnd(List<BagItem> p1)
	{
		ShowRewardUITask.StartUITask(p1, p2: false, PlayDiceIdle);
		RefreshLuckyProgress();
		RefreshPlayBtn();
		RefreshRewardProgress();
		PlayActorIdle();
		if (EventOnCurrencyChange != null)
		{
			EventOnCurrencyChange();
		}
	}

	private void RefreshActivityTime()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(RotaryTableUtils.GetActivityId());
		m_activityTimeTxt.text = OperateActivityUIUtil.GetTimeStr(activityInfo);
		m_rewardTimeTxt.text = OperateActivityUIUtil.GetRewardTimeStr(activityInfo);
	}

	private void InitRewardProgressBar()
	{
		for (int i = 0; i < 4; i++)
		{
			GameObjectInstanteUtil.Instantiate(m_rewardItemPrefab, m_rewardItemRoot);
		}
		List<ConfigDataDiceAroundRewardInfo> list = new List<ConfigDataDiceAroundRewardInfo>(5);
		RotaryTableUtils.GetCurActivityCycleRewardList(list);
		for (int j = 0; j < m_rewardItemRoot.childCount; j++)
		{
			RotaryTableProgressItemUIController rotaryTableProgressItemUIController = GameObjectUtility.AddControllerToGameObject<RotaryTableProgressItemUIController>(m_rewardItemRoot.GetChild(m_rewardItemRoot.childCount - 1 - j).gameObject);
			rotaryTableProgressItemUIController.EventOnReqGetReward = OnEventReqGetCycleReward;
			if ((bool)rotaryTableProgressItemUIController)
			{
				Transform transform = m_rewardItemTxtRoot.Find($"Text{j + 1}/ValuText");
				rotaryTableProgressItemUIController.m_cycleTxt = ((transform != null) ? transform.GetComponent<Text>() : null);
			}
			m_progressItemUIList.Add(rotaryTableProgressItemUIController);
			ConfigDataDiceAroundRewardInfo configDataDiceAroundRewardInfo = ((j < list.Count) ? list.get_Item(j) : null);
			RotaryTableProgressItemData rotaryTableProgressItemData = new RotaryTableProgressItemData();
			if (configDataDiceAroundRewardInfo != null)
			{
				rotaryTableProgressItemData.id = configDataDiceAroundRewardInfo.ID;
				rotaryTableProgressItemData.value = configDataDiceAroundRewardInfo.Around;
				rotaryTableProgressItemData.dropId = configDataDiceAroundRewardInfo.Reward;
			}
			m_progressItemDataList.Add(rotaryTableProgressItemData);
		}
	}

	private void RefreshRewardProgress()
	{
		bool p = false;
		int currentCycle = RotaryTableUtils.GetCurrentCycle();
		for (int i = 0; i < m_progressItemUIList.Count; i++)
		{
			if (i < m_progressItemDataList.Count)
			{
				RotaryTableProgressItemData rotaryTableProgressItemData = m_progressItemDataList.get_Item(i);
				if (rotaryTableProgressItemData.id > 0 && rotaryTableProgressItemData.dropId > 0)
				{
					if (currentCycle >= rotaryTableProgressItemData.value)
					{
						if (RotaryTableUtils.HasGotCycleReward(rotaryTableProgressItemData.value))
						{
							rotaryTableProgressItemData.rewardState = RotaryTableProgressItemData.RewardState.Got;
						}
						else
						{
							rotaryTableProgressItemData.rewardState = RotaryTableProgressItemData.RewardState.CanGet;
						}
					}
					else
					{
						rotaryTableProgressItemData.rewardState = RotaryTableProgressItemData.RewardState.Cant;
					}
				}
				else
				{
					rotaryTableProgressItemData.rewardState = RotaryTableProgressItemData.RewardState.Cant;
				}
				if (rotaryTableProgressItemData.rewardState == RotaryTableProgressItemData.RewardState.CanGet)
				{
					p = true;
				}
				m_progressItemUIList.get_Item(i).Refresh(i, rotaryTableProgressItemData);
			}
			else
			{
				m_progressItemUIList.get_Item(i).Refresh(i, null);
			}
		}
		m_progressBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, CycleValue2Progress(currentCycle));
		m_cycleTxt.text = currentCycle.ToString();
		m_arrowBtnRedPointObj.SetActiveSafely(p);
	}

	private void InitLuckyProgress()
	{
		m_luckyAnimator.enabled = false;
		m_luckyAnimation.enabled = false;
		m_luckyProgressClip = m_luckyAnimation.clip;
		if (!(m_luckyProgressClip == null))
		{
			return;
		}
		AnimatorClipInfo[] currentAnimatorClipInfo = m_luckyAnimator.GetCurrentAnimatorClipInfo(0);
		if (currentAnimatorClipInfo == null)
		{
			return;
		}
		for (int i = 0; i < currentAnimatorClipInfo.Length; i++)
		{
			if (currentAnimatorClipInfo[i].clip.name == "Slider")
			{
				m_luckyProgressClip = currentAnimatorClipInfo[i].clip;
				break;
			}
		}
	}

	private void RefreshLuckyProgress()
	{
		int currentLuckyValue = GetCurrentLuckyValue();
		m_luckyTxt.text = currentLuckyValue.ToString();
		if (m_luckyProgressClip != null)
		{
			int maxLuckyValue = GetMaxLuckyValue();
			float num = ((maxLuckyValue > 0) ? ((float)currentLuckyValue / (float)maxLuckyValue) : 1f);
			m_luckyProgressClip.SampleAnimation(m_luckyAnimator.gameObject, Mathf.Clamp01(1f - num));
		}
	}

	private void CreateTable()
	{
		for (int i = 0; i < 20; i++)
		{
			if (i % 5 != 0)
			{
				Transform transform = m_tableRoot.Find("LittleItemDummy" + i);
				if (transform != null)
				{
					GameObject p = GameObjectInstanteUtil.Instantiate(m_tableCellPrefab, transform);
					p.SetActiveSafely(p2: true);
					m_cellUIList[i] = InitTableCell(p);
				}
			}
		}
		m_tableCellPrefab.SetActiveSafely(p2: false);
		m_cellUIList[0] = InitTableCell(m_yellowBackCell);
		m_cellUIList[5] = InitTableCell(m_greenRightCell);
		m_cellUIList[10] = InitTableCell(m_yellowFrontCell);
		m_cellUIList[15] = InitTableCell(m_greenLeftCell);
		for (int j = 0; j < m_cellUIList.Length; j++)
		{
			m_cellUIList[j].Refresh(j);
		}
	}

	private RotaryTableCellUIController InitTableCell(GameObject p1)
	{
		return GameObjectUtility.AddControllerToGameObject<RotaryTableCellUIController>(p1);
	}

	private void CreateDiceAndActor()
	{
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/shaizi/shaizi_Graphic_Prefab.prefab");
		if (gameObject != null)
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(gameObject, m_diceRoot);
			SpineActor component = gameObject2.GetComponent<SpineActor>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			m_diceGraphic = gameObject2.GetComponent<SkeletonGraphic>();
			if (m_diceGraphic != null)
			{
				try
				{
					m_diceAnimState = m_diceGraphic.AnimationState;
					m_diceGraphic.Initialize(overwrite: false);
				}
				catch
				{
				}
			}
		}
		else
		{
			Debug.LogErrorFormat("找不到骰子立绘（spine）， 资源路径:{0}", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/shaizi/shaizi_Graphic_Prefab.prefab");
		}
		GameObject gameObject3 = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/mao/mao_Graphic_Prefab.prefab");
		if (gameObject3 != null)
		{
			GameObject gameObject4 = GameObjectInstanteUtil.Instantiate(gameObject3, m_actorRoot);
			SpineActor component2 = gameObject4.GetComponent<SpineActor>();
			if (component2 != null)
			{
				UnityEngine.Object.Destroy(component2);
			}
			m_actorGraphic = gameObject4.GetComponent<SkeletonGraphic>();
			if (m_actorGraphic != null)
			{
				try
				{
					m_actorAnimState = m_actorGraphic.AnimationState;
					m_actorGraphic.Initialize(overwrite: false);
				}
				catch
				{
				}
			}
		}
		else
		{
			Debug.LogErrorFormat("找不到猫的立绘（spine）， 资源路径:{0}", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/mao/mao_Graphic_Prefab.prefab");
		}
	}

	private void RefreshPlayBtn()
	{
		bool flag = RotaryTableUtils.IsFuncOpen(p1: false) && RotaryTableUtils.IsActivityInOperation(p1: false);
		bool flag2 = GameStaticVar.gamePlayer._0024dRD() > 0;
		m_oneBtnCostValueTxt.text = GetOnePrice().ToString();
		m_oneBtnCostIcon.SetActiveSafely(flag && !flag2);
		m_oneBtnTitleObj.SetActiveSafely(flag);
		m_oneBtnOverObj.SetActiveSafely(!flag);
		m_oneBtnFreeObj.SetActiveSafely(flag & flag2);
		m_oneBtnRedPointObj.SetActiveSafely(p2: false);
		m_tenBtnCostValueTxt.text = GetTenPrice().ToString();
		m_tenBtnCostIcon.SetActiveSafely(flag);
		m_tenBtnTitleObj.SetActiveSafely(flag);
		m_tenBtnOverObj.SetActiveSafely(!flag);
		m_tenBtnFreeObj.SetActiveSafely(p2: false);
	}

	private void SetActorPos(int p1, bool p2 = true)
	{
		p1 %= 20;
		if (p1 < 0)
		{
			p1 += 20;
		}
		if (m_actorGraphic != null)
		{
			m_actorGraphic.transform.position = m_cellUIList[p1].transform.position;
			m_actorGraphic.transform.localScale = new Vector3(m_actorRotation[p1 / 5], 1f, 1f);
		}
		if (p2)
		{
			SetStepOnTableCell(p1);
		}
	}

	private void SetStepOnTableCell(int p1)
	{
		p1 %= 20;
		if (p1 < 0)
		{
			p1 += 20;
		}
		for (int i = 0; i < m_cellUIList.Length; i++)
		{
			if (i == p1)
			{
				m_cellUIList[i].SetUIState(RotaryTableCellUIController.EState.StopAtAnim, p2: true);
			}
			else
			{
				m_cellUIList[i].SetUIState(RotaryTableCellUIController.EState.Up, p2: true);
			}
		}
	}

	private void PlayDiceEffect(int p1)
	{
		if (p1 == 0)
		{
			m_diceEffectStateCtrl.SetToUIStateExtra("ShowBlue");
			return;
		}
		Sprite sprite = null;
		switch (p1)
		{
		case 1:
			sprite = ((m_cacheImg1 != null) ? m_cacheImg1.sprite : null);
			break;
		case 2:
			sprite = ((m_cacheImg2 != null) ? m_cacheImg2.sprite : null);
			break;
		case 3:
			sprite = ((m_cacheImg3 != null) ? m_cacheImg3.sprite : null);
			break;
		case 4:
			sprite = ((m_cacheImg4 != null) ? m_cacheImg4.sprite : null);
			break;
		case 5:
			sprite = ((m_cacheImg5 != null) ? m_cacheImg5.sprite : null);
			break;
		case 6:
			sprite = ((m_cacheImg6 != null) ? m_cacheImg6.sprite : null);
			break;
		}
		m_diceEffectYellowImg1.sprite = sprite;
		m_diceEffectYellowImg2.sprite = sprite;
		m_diceEffectYellowImg3.sprite = sprite;
		m_diceEffectYellowImg4.sprite = sprite;
		m_diceEffectStateCtrl.SetToUIStateExtra("ShowNormal");
	}

	private void HideDiceEffect()
	{
		m_diceEffectStateCtrl.SetActiveSafely(p2: false);
	}

	private void PlayActorTransmitEffect(int p1)
	{
		p1 = Mathf.Max(0, p1) % 20;
		m_actorTransmitEffectStateCtrl.transform.position = m_cellUIList[p1].transform.position;
		m_actorTransmitEffectStateCtrl.SetToUIStateExtra("Show");
	}

	private void HideActorTransmitEffect()
	{
		m_actorTransmitEffectStateCtrl.SetActiveSafely(p2: false);
	}

	private void PlayDiceIdle()
	{
		if (m_diceAnimState != null)
		{
			try
			{
				m_diceAnimState.SetAnimation(0, "idle", loop: true).MixDuration = 0f;
			}
			catch
			{
			}
		}
		if (ActionOnRewardPanelClose != null)
		{
			ActionOnRewardPanelClose();
		}
	}

	private void PlayActorIdle()
	{
		if (m_actorAnimState != null)
		{
			try
			{
				m_actorAnimState.SetAnimation(0, "idle", loop: true);
			}
			catch
			{
			}
		}
	}

	private void PlayActorJump()
	{
		if (m_actorAnimState != null)
		{
			try
			{
				m_actorAnimState.SetAnimation(0, "move", loop: false);
				AudioPlayUtility.PlayUISound("UI_CatDice_Cat_Jump", m_actorGraphic.gameObject);
			}
			catch
			{
			}
		}
	}

	private void Play(int p1, bool p2, int p3, int p4, bool p5, Action p6)
	{
		StopAllCoroutines();
		StartCoroutine(PlayAnimCoroutine(p1, p2, p3, p4, p5, p6));
	}

	private IEnumerator PlayAnimCoroutine(int p1, bool p2, int p3, int p4, bool p5, Action p6)
	{
		m_isPlaying = true;
		if (p2)
		{
			yield return PlayDiceSpecialAnim(p1);
		}
		else
		{
			yield return PlayDiceNormalAnim(p1);
		}
		if (p5)
		{
			yield return PlayActorTransmitAnim(p3, p4);
		}
		else
		{
			yield return PlayActorMoveAnim(p3, p4);
		}
		m_isPlaying = false;
		HideDiceEffect();
		HideActorTransmitEffect();
		p6?.Invoke();
	}

	private IEnumerator PlayDiceNormalAnim(int p1)
	{
		Debug.Log("骰子一般动画，point = " + p1);
		p1 = Mathf.Clamp(p1, 1, 6);
		string playAnim = "point" + p1;
		float endTime = Time.time + 1f;
		try
		{
			AudioPlayUtility.PlayUISound("UI_CatDice_Dice_Rotate", m_diceGraphic.gameObject);
			TrackEntry trackEntry = m_diceAnimState.SetAnimation(0, "roll", loop: true);
			endTime = Time.time + trackEntry.Animation.Duration;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
		while (Time.time < endTime)
		{
			yield return null;
		}
		endTime = Time.time + diceResultShowTime;
		try
		{
			m_diceAnimState.SetAnimation(0, playAnim, loop: true).MixDuration = 0f;
		}
		catch (Exception ex2)
		{
			Debug.LogError(ex2);
		}
		PlayDiceEffect(p1);
		while (Time.time < endTime)
		{
			yield return null;
		}
	}

	private IEnumerator PlayDiceSpecialAnim(int p1)
	{
		Debug.Log("骰子特殊动画，point = " + p1);
		float endTime = Time.time + 1f;
		try
		{
			AudioPlayUtility.PlayUISound("UI_CatDice_Dice_Rotate", m_diceGraphic.gameObject);
			TrackEntry trackEntry = m_diceAnimState.SetAnimation(0, "goldroll", loop: true);
			endTime = Time.time + trackEntry.Animation.Duration;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
		while (Time.time < endTime)
		{
			yield return null;
		}
		endTime = Time.time + diceResultShowTime;
		try
		{
			m_diceAnimState.SetAnimation(0, "goldpoint", loop: true).MixDuration = 0f;
		}
		catch (Exception ex2)
		{
			Debug.LogError(ex2);
		}
		PlayDiceEffect(0);
		while (Time.time < endTime)
		{
			yield return null;
		}
	}

	private IEnumerator PlayActorTransmitAnim(int p1, int p2)
	{
		Debug.Log("传送，from = " + p1 + ", to= " + p2);
		p1 = Mathf.Max(0, p1) % 20;
		p2 = Mathf.Max(0, p2) % 20;
		if (m_actorGraphic == null)
		{
			SetActorPos(p2);
			yield break;
		}
		SetActorPos(p1);
		PlayActorTransmitEffect(p1);
		m_actorRoot.SetActiveSafely(p2: false);
		float endTime = Time.time + actorTransEffectTime;
		while (Time.time < endTime)
		{
			yield return null;
		}
		PlayActorTransmitEffect(p2);
		m_actorRoot.SetActiveSafely(p2: true);
		SetActorPos(p2);
		PlayActorIdle();
		endTime = Time.time + actorTransEffectTime;
		while (Time.time < endTime)
		{
			yield return null;
		}
	}

	private IEnumerator PlayActorMoveAnim(int p1, int p2)
	{
		Debug.Log("移动，from = " + p1 + ", to= " + p2);
		p1 = Mathf.Max(0, p1);
		p2 = Mathf.Max(0, p2);
		m_toAnimCell = p2;
		m_currAnimCell = p1;
		int m_nextAnimCell = (m_currAnimCell + 1) % 20;
		if (p1 >= p2)
		{
			SetActorPos(p2);
			yield break;
		}
		SetActorPos(p1);
		if (m_actorGraphic == null)
		{
			SetActorPos(p2);
			yield break;
		}
		float time = Time.time;
		float startTime = time;
		float jumpOutTime = jumpTime * jumpOutProportion;
		bool isJumping = false;
		while (m_currAnimCell < m_toAnimCell)
		{
			time = Time.time;
			if (time >= startTime + jumpTime)
			{
				m_cellUIList[m_currAnimCell % 20].SetUIState(RotaryTableCellUIController.EState.UpAnim, p2: false);
				if (m_currAnimCell + 1 == m_toAnimCell)
				{
					m_cellUIList[m_nextAnimCell].SetUIState(RotaryTableCellUIController.EState.StopAtAnim, p2: false);
				}
				else
				{
					m_cellUIList[m_nextAnimCell].SetUIState(RotaryTableCellUIController.EState.DownAnim, p2: false);
				}
				m_currAnimCell++;
				m_nextAnimCell = (m_currAnimCell + 1) % 20;
				isJumping = false;
				startTime = time;
				SetActorPos(m_currAnimCell, p2: false);
				if (m_currAnimCell >= m_toAnimCell)
				{
					PlayActorIdle();
				}
			}
			else
			{
				if (time >= startTime + jumpOutTime)
				{
					RotaryTableCellUIController rotaryTableCellUIController = m_cellUIList[m_currAnimCell % 20];
					if (rotaryTableCellUIController.uiState == RotaryTableCellUIController.EState.DownAnim || rotaryTableCellUIController.uiState == RotaryTableCellUIController.EState.StopAtAnim)
					{
						rotaryTableCellUIController.SetUIState(RotaryTableCellUIController.EState.UpAnim, p2: false);
					}
				}
				if (!isJumping && m_currAnimCell < m_toAnimCell)
				{
					PlayActorJump();
					isJumping = true;
				}
				Vector3 position = m_cellUIList[m_currAnimCell % 20].transform.position;
				Vector3 position2 = m_cellUIList[m_nextAnimCell].transform.position;
				float num = (time - startTime) / jumpTime;
				m_actorGraphic.transform.position = Vector3.Lerp(position, position2, num * num);
				m_actorGraphic.transform.localScale = new Vector3(m_actorRotation[m_currAnimCell % 20 / 5], 1f, 1f);
			}
			yield return null;
		}
	}

	private float CycleValue2Progress(int p1)
	{
		for (int i = 0; i < m_progressItemDataList.Count; i++)
		{
			if (p1 < m_progressItemDataList.get_Item(i).value)
			{
				if (i > 0)
				{
					int value = m_progressItemDataList.get_Item(i - 1).value;
					float num = Mathf.Max(1, m_progressItemDataList.get_Item(i).value - value);
					return ((float)(i - 1) + Mathf.Clamp01((float)(p1 - value) / num)) * m_progressItemHeight1 + m_progressItemHeight0;
				}
				int num2 = 0;
				float num3 = Mathf.Max(1, m_progressItemDataList.get_Item(i).value - num2);
				return Mathf.Clamp01((float)(p1 - num2) / num3) * (m_progressItemHeight0 - m_progressStartHeight) + m_progressStartHeight;
			}
		}
		return m_progressItemHeight0 + m_progressItemHeight1 * (float)(m_progressItemDataList.Count - 1);
	}

	private int GetCurrentCell()
	{
		return GameStaticVar.gamePlayer._0024ERD();
	}

	private int GetCurrentLuckyValue()
	{
		return GameStaticVar.gamePlayer._0024DRD();
	}

	private int GetMaxLuckyValue()
	{
		return ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DiceMaxLuckyValue);
	}

	private int GetOnePrice()
	{
		return Mathf.Max(1, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DiceDrawPrice));
	}

	private int GetTenPrice()
	{
		return Mathf.Max(1, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DiceTenDrawPrice));
	}
}
