using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class PayloadScoreboardTeamGroupRoot
{
	private const int ArriveCheckPointTipsId_Team = 1812;

	private const int DynamicSpawnPointTipsId_Team = 1813;

	private const int ArriveCheckPointTipsId_Enemy = 1814;

	private const int DynamicSpawnPointTipsId_Enemy = 1815;

	private const int LoseCheckPointTipsId_Team = 1827;

	private const int LoseCheckPointTipsId_Enemy = 1828;

	private const int MyTeamTextId = 925;

	private const int EnemyTeamTextId = 926;

	private bool CheckPointTipsShowed;

	private bool IsSelf;

	private uint TeamGroupId;

	private bool CheckPointOpen;

	private bool TargetPointOpen;

	private Slider MoveSlider;

	private Image TargetPointIcon;

	private Image SliderDown;

	private Image SliderUp;

	private Transform SliderActionArr;

	private Slider scoreEntitySlider;

	private Image ScoreEntityIcon;

	private Transform ScoreEntityEff;

	private Image DisBg;

	private Image DisTag;

	private UITextMeshPro DisHead;

	private UITextMeshPro DisTail;

	private Slider ShadowSlider;

	private Transform ShadowTag;

	private Slider CheckPointSlider;

	private Transform CheckPointIconRoot;

	private Image CheckPointIcon;

	private Animation mCheckPointAnim;

	private Animation mTargetAnim;

	private Color mColorTeamFull = new Color(0f, 1f, 217f / 255f, 1f);

	private Color mColorTeamHalf = new Color(0.18f, 0.26f, 0.35f, 1f);

	private Color mColorEnemyFull = new Color(1f, 0.427451f, 0.427451f, 1f);

	private Color mColorEnemyHalf = new Color(0.3f, 0.08f, 0.075f, 1f);

	private const string AudioOurCheckPoint = "play_ui_push_ourcheckpoint";

	private const string AudioEnemyCheckpoint = "play_ui_push_enemycheckpoint";

	private const string mCheckPointOpenAnim = "Ani_CheckPoint1_In";

	private const string mCheckPointCloseAnim = "Ani_CheckPoint1_Out";

	private const string mTargeetPointArriveAnim = "Ani_CheckPoint2_In";

	public Color GetColorFull()
	{
		if (!IsSelf)
		{
			return mColorEnemyFull;
		}
		return mColorTeamFull;
	}

	public Color GetColorHalf()
	{
		if (!IsSelf)
		{
			return mColorEnemyHalf;
		}
		return mColorTeamHalf;
	}

	public void InitTrans(World _world, MonoPayloadScoreboardPanelController monoData, bool _isSelf, uint _localTeamGroupId, PayloadGameModeComponent _payloadCom)
	{
		IsSelf = _isSelf;
		TeamGroupId = (IsSelf ? _localTeamGroupId : ((_localTeamGroupId != 1) ? 1u : 2u));
		if (IsSelf)
		{
			InitLeft(monoData);
		}
		else
		{
			InitRight(monoData);
		}
		InitAnims();
		InitColors();
		InitCheckPoint(_payloadCom);
		CheckPointOpen = false;
		TargetPointOpen = false;
	}

	private void InitLeft(MonoPayloadScoreboardPanelController monoData)
	{
		MoveSlider = monoData.sliderLeftTeam;
		MoveSlider.value = 0f;
		SliderActionArr = monoData.transMaskL;
		UIUtils.SetActive(SliderActionArr.gameObject, flag: false);
		SliderDown = monoData.imgLeftTeamSliderDown;
		SliderUp = monoData.imgLeftTeamSlider;
		if (IsSelf)
		{
			ScoreEntityIcon = monoData.imgLeftTagSelf;
			ScoreEntityEff = monoData.transLeftTagEffSelf;
			UIUtils.SetActive(ScoreEntityIcon.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgLeftTagEnemy.gameObject, flag: false);
		}
		else
		{
			ScoreEntityIcon = monoData.imgLeftTagEnemy;
			ScoreEntityEff = monoData.transLeftTagEffEnemy;
			UIUtils.SetActive(ScoreEntityIcon.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgLeftTagSelf.gameObject, flag: false);
		}
		scoreEntitySlider = monoData.sliderLeftScoreEntity;
		scoreEntitySlider.value = 0f;
		ShadowSlider = monoData.sliderLeftShadow;
		ShadowTag = monoData.transLeftTagShadow;
		CheckPointSlider = monoData.sliderLeftCheckPoint;
		CheckPointIconRoot = monoData.transLeftCheckPointRoot;
		CheckPointIcon = (IsSelf ? monoData.imgLeftCheckPoint : monoData.imgRightCheckPoint);
		TargetPointIcon = monoData.imgLeftTarget;
		DisBg = monoData.imgLeftDisBg;
		DisTag = monoData.imgLeftDisTag;
		DisHead = monoData.txtLeftDisHead;
		DisTail = monoData.txtLeftDisTail;
	}

	private void InitRight(MonoPayloadScoreboardPanelController monoData)
	{
		MoveSlider = monoData.sliderRightTeam;
		MoveSlider.value = 0f;
		SliderActionArr = monoData.transMaskR;
		UIUtils.SetActive(SliderActionArr.gameObject, flag: false);
		SliderDown = monoData.imgRightTeamSliderDown;
		SliderUp = monoData.imgRightTeamSlider;
		if (IsSelf)
		{
			ScoreEntityIcon = monoData.imgRightTagSelf;
			ScoreEntityEff = monoData.transRightTagEffSelf;
			UIUtils.SetActive(ScoreEntityIcon.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgRightTagEnemy.gameObject, flag: false);
		}
		else
		{
			ScoreEntityIcon = monoData.imgRightTagEnemy;
			ScoreEntityEff = monoData.transRightTagEffEnemy;
			UIUtils.SetActive(ScoreEntityIcon.gameObject, flag: true);
			UIUtils.SetActive(monoData.imgRightTagSelf.gameObject, flag: false);
		}
		scoreEntitySlider = monoData.sliderRightScoreEntity;
		scoreEntitySlider.value = 0f;
		ShadowSlider = monoData.sliderRightShadow;
		ShadowTag = monoData.transRightTagShadow;
		CheckPointSlider = monoData.sliderRightCheckPoint;
		CheckPointIconRoot = monoData.transRightCheckPointRoot;
		CheckPointIcon = (IsSelf ? monoData.imgLeftCheckPoint : monoData.imgRightCheckPoint);
		TargetPointIcon = monoData.imgRightTarget;
		DisBg = monoData.imgRightDisBg;
		DisTag = monoData.imgRightDisTag;
		DisHead = monoData.txtRightDisHead;
		DisTail = monoData.txtRightDisTail;
	}

	private void InitColors()
	{
		SliderDown.color = GetColorHalf();
		SliderUp.color = GetColorFull();
	}

	private void InitCheckPoint(PayloadGameModeComponent _payloadCom)
	{
		if (_payloadCom.CheckPointDis > 0f)
		{
			UIUtils.SetActive(CheckPointIcon.gameObject, flag: true);
			CheckPointSlider.value = _payloadCom.CheckPointDis / _payloadCom.TargetMoveDis;
			CheckPointIcon.transform.position = CheckPointIconRoot.position;
		}
		else
		{
			UIUtils.SetActive(CheckPointIcon.gameObject, flag: false);
		}
	}

	private void InitAnims()
	{
		if ((object)mCheckPointAnim == null)
		{
			mCheckPointAnim = CheckPointIcon.gameObject.GetComponent<Animation>();
		}
		if ((object)mTargetAnim == null)
		{
			mTargetAnim = TargetPointIcon.gameObject.GetComponent<Animation>();
		}
	}

	public void RefreshData(World _world, PayloadGameModeComponent _payloadCom)
	{
		GameStateComponent singletonComponent = _world.GetSingletonComponent<GameStateComponent>();
		bool flag = singletonComponent.CurrentRoundEndReason == RoundEndReason.PayloadArrive && singletonComponent.CurrentRoundWinGroupID == TeamGroupId;
		float moveDisSelf = (flag ? _payloadCom.TargetMoveDis : _payloadCom.GetMoveDis(_world, TeamGroupId));
		RefreshSelfMoveDis(_world, _payloadCom, moveDisSelf);
		RefreshEnemyMoveDis(_world, _payloadCom, moveDisSelf);
		RefreshScoreEntityTag(_world, _payloadCom);
		RefreshCheckPoint(_world, _payloadCom);
		RefreshTargetPoint(flag);
	}

	private void RefreshSelfMoveDis(World _world, PayloadGameModeComponent _payloadCom, float _moveDisSelf)
	{
		if (_moveDisSelf > 0f)
		{
			MoveSlider.value = _moveDisSelf / _payloadCom.TargetMoveDis;
			int num = (int)(_moveDisSelf * 100f);
			int value = num / 100;
			int value2 = num % 100;
			DisHead.SetText(IntToStringCache.ToStringCached(value));
			DisTail.SetText(IntToStringCache.ToD2StringCached(value2));
		}
		else
		{
			MoveSlider.value = 0f;
			DisHead.SetText(IntToStringCache.ToStringCached(0));
			DisTail.SetText(IntToStringCache.ToD2StringCached(0));
		}
	}

	private void RefreshEnemyMoveDis(World _world, PayloadGameModeComponent _payloadCom, float _moveDisSelf)
	{
		uint teamGroupId = ((TeamGroupId != 1) ? 1u : 2u);
		float moveDis = _payloadCom.GetMoveDis(_world, teamGroupId);
		if (moveDis > _moveDisSelf)
		{
			UIUtils.SetActive(ShadowTag.gameObject, flag: true);
			ShadowSlider.value = ((moveDis > 0f) ? (moveDis / _payloadCom.TargetMoveDis) : 0f);
		}
		else
		{
			UIUtils.SetActive(ShadowTag.gameObject, flag: false);
		}
	}

	private void RefreshScoreEntityTag(World _world, PayloadGameModeComponent _payloadCom)
	{
		scoreEntitySlider.value = MoveSlider.value;
		uint holdingTeamGroupId = _payloadCom.GetHoldingTeamGroupId();
		UIUtils.SetActive(ScoreEntityEff.gameObject, holdingTeamGroupId == TeamGroupId);
		UIUtils.SetActive(SliderActionArr.gameObject, holdingTeamGroupId == TeamGroupId);
	}

	private void RefreshCheckPoint(World _world, PayloadGameModeComponent _payloadCom)
	{
		if (!(_payloadCom.CheckPointDis > 0f))
		{
			return;
		}
		bool flag = _payloadCom.CheckPointTriggerTeamGroupId == TeamGroupId;
		if (CheckPointOpen && !flag)
		{
			CheckPointOpen = flag;
			mCheckPointAnim.Play("Ani_CheckPoint1_Out");
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(IsSelf ? 1827 : 1828);
		}
		else if (!CheckPointOpen & flag)
		{
			CheckPointOpen = flag;
			mCheckPointAnim.Play("Ani_CheckPoint1_In");
			if (!CheckPointTipsShowed)
			{
				AudioManager.Instance.PostVFXEvent(IsSelf ? "play_ui_push_ourcheckpoint" : "play_ui_push_enemycheckpoint");
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(IsSelf ? 1812 : 1814);
				CheckPointTipsShowed = true;
			}
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(IsSelf ? 1813 : 1815);
		}
	}

	private void RefreshTargetPoint(bool _selfArrive)
	{
		if (_selfArrive && !TargetPointOpen)
		{
			TargetPointOpen = true;
			mTargetAnim.Play("Ani_CheckPoint2_In");
		}
	}
}
