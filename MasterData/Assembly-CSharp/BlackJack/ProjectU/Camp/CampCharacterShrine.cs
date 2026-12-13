using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCharacterShrine : CampCharacter
{
	public static CampCharacterShrine s_Instance;

	private bool bUIOpen;

	public ShrineState m_curState = ShrineState.None;

	public float m_fRefreshTimer;

	private CampShrineHud m_ShrineHud;

	private Transform m_RwdObjRoot;

	private Transform m_IdleObjRoot;

	private Transform m_RaffleObjRoot;

	private Transform m_Raffle1ObjRoot;

	private Transform m_Raffle2ObjRoot;

	private Transform m_ReadyObjRoot;

	private Transform m_BonusSRObjRoot;

	private Transform m_BonusSSRObjRoot;

	private int m_curShrineShowId = -1;

	private CinemachineVirtualCamera m_virtualCamera;

	public override List<int> PopMsgs
	{
		get
		{
			if (m_curState == ShrineState.Concealment || m_curState == ShrineState.None)
			{
				return base.PopMsgs;
			}
			return null;
		}
	}

	public override List<ConfigDataOperationInCamp> InteractPopMsgs
	{
		get
		{
			if (m_curState == ShrineState.Concealment || m_curState == ShrineState.None || m_curState == ShrineState.Demand)
			{
				return base.InteractPopMsgs;
			}
			return null;
		}
	}

	protected override string DefaultAnimation
	{
		get
		{
			switch (m_curState)
			{
			case ShrineState.Demand:
			case ShrineState.Concealment:
			case ShrineState.None:
				return "Idle01";
			case ShrineState.Work:
			case ShrineState.DailyReward:
			case ShrineState.AccumulateReward:
				return "Building";
			default:
				return base.DefaultAnimation;
			}
		}
	}

	protected override void Initial()
	{
		base.Initial();
		ChrObj.transform.localScale = Vector3.one;
		s_Instance = this;
		m_IdleObjRoot = ChrObj.transform.Find("IdleRoot");
		m_RwdObjRoot = ChrObj.transform.Find("RwdRoot");
		m_RaffleObjRoot = ChrObj.transform.Find("RaffleRoot");
		m_Raffle1ObjRoot = ChrObj.transform.Find("Raffle1Root");
		m_Raffle2ObjRoot = ChrObj.transform.Find("Raffle2Root");
		m_ReadyObjRoot = ChrObj.transform.Find("ReadyRoot");
		m_BonusSRObjRoot = ChrObj.transform.Find("BonusSRRoot");
		m_BonusSSRObjRoot = ChrObj.transform.Find("BonusSSRRoot");
		if (m_virtualCamera == null)
		{
			m_virtualCamera = ChrObj.GetComponentInChildren<CinemachineVirtualCamera>();
		}
		else
		{
			m_virtualCamera.transform.SetParent(ChrObj.transform);
			Transform transform = ChrObj.transform.Find("LookAtCam");
			m_virtualCamera.transform.position = transform.transform.position;
			m_virtualCamera.transform.rotation = transform.transform.rotation;
			m_virtualCamera.transform.localScale = transform.transform.localScale;
			m_virtualCamera.enabled = false;
			m_virtualCamera.LookAt = ChrObj.transform.Find("lookatroot");
		}
		m_ShrineHud = null;
		RefreshState(_1: true);
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTributeAck += OnRecvTribute;
			projectUPlayerContext.EventOnAccumulateReward += OnRecvAccReward;
			projectUPlayerContext.EventOnDailyReward += OnRecvDailyReward;
			projectUPlayerContext.EventOnLastReward += OnRecvLastReward;
		}
		ConfigDataShrineShowInfo configDataShrineShowInfo = ConfigDataLoader.Instance.GetConfigDataShrineShowInfo(m_curShrineShowId);
		if (configDataShrineShowInfo != null && !configDataShrineShowInfo.Transform.IsNullOrEmpty())
		{
			Transform transform2 = ChrObj.transform;
			TransformInfo transformInfo = configDataShrineShowInfo.Transform.get_Item(0);
			Vector3 localPosition = new Vector3((float)transformInfo.X / 10f, (float)transformInfo.Y / 10f, (float)transformInfo.Z / 10f);
			transform2.localPosition = localPosition;
			Vector3 eulerAngles = ChrObj.transform.rotation.eulerAngles;
			eulerAngles.y = (float)transformInfo.Rotation / 10f;
			transform2.localRotation = Quaternion.Euler(eulerAngles);
			transform2.localScale = new Vector3((float)transformInfo.Scale / 10f, (float)transformInfo.Scale / 10f, (float)transformInfo.Scale / 10f);
			if (configDataShrineShowInfo.Layer > 0)
			{
				transform2.SetLayerRecursively(configDataShrineShowInfo.Layer);
			}
		}
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.CampShrine_Preview, OnShrineShowChange);
	}

	protected override int GetReplaceCharID(ConfigDataCharacterInCamp _1)
	{
		int num = ((m_curShrineShowId >= 0) ? m_curShrineShowId : GameStaticVar.gamePlayer._0024YtD());
		if (num > 0)
		{
			ConfigDataShrineShowInfo configDataShrineShowInfo = ConfigDataLoader.Instance.GetConfigDataShrineShowInfo(num);
			m_curShrineShowId = num;
			if (configDataShrineShowInfo != null)
			{
				return configDataShrineShowInfo.CharacterID;
			}
		}
		return base.GetReplaceCharID(_1);
	}

	private void OnRecvTribute(int _1)
	{
		m_fRefreshTimer = 5f;
	}

	private void OnRecvAccReward(int _1, List<BagItem> _1)
	{
		m_fRefreshTimer = 5f;
	}

	private void OnRecvDailyReward(int _1, List<BagItem> _1, List<BagItem> _1)
	{
		m_fRefreshTimer = 5f;
	}

	private void OnRecvLastReward(int _1, List<BagItem> _1, List<BagItem> _1)
	{
		m_fRefreshTimer = 5f;
	}

	private void OnShrineShowChange(int _1)
	{
		if (m_curShrineShowId != _1)
		{
			m_curShrineShowId = _1;
			ConfigDataCharacterInCamp conf = Conf;
			Conf = null;
			if (m_virtualCamera != null)
			{
				m_virtualCamera.transform.SetParent(m_chrParent.transform);
			}
			CreateCharacter(ConfRefresh, conf, m_isInDoorCamp);
			if (m_virtualCamera != null)
			{
				m_virtualCamera.enabled = true;
			}
			if (GetCurState() == ShrineState.Demand)
			{
				OnReadyDemand();
			}
		}
	}

	public override void Destroy()
	{
		base.Destroy();
		if (s_Instance == this)
		{
			s_Instance = null;
		}
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTributeAck -= OnRecvTribute;
			projectUPlayerContext.EventOnAccumulateReward -= OnRecvAccReward;
			projectUPlayerContext.EventOnDailyReward -= OnRecvDailyReward;
			projectUPlayerContext.EventOnLastReward -= OnRecvLastReward;
		}
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.CampShrine_Preview, OnShrineShowChange);
	}

	public override void RefreshDialogue()
	{
		base.RefreshDialogue();
		RefreshState(_1: true);
	}

	public override void OnInteraction()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Shrine) || !CampMapTask.Instance.CanInteractionWithScene(_1: true))
		{
			return;
		}
		if (m_availableOpes.Count > 0)
		{
			base.OnInteraction();
			return;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Shrine, _1: false))
		{
			base.OnInteraction();
			return;
		}
		if ((bool)m_virtualCamera)
		{
			m_virtualCamera.enabled = true;
		}
		OpenShrineUI();
	}

	public void OpenShrineUI()
	{
		bUIOpen = true;
		m_RwdObjRoot.SetActiveSafely(_1: false);
		CampShrineUITask.StartUITask(null, () =>
		{
			if (m_virtualCamera != null)
			{
				m_virtualCamera.enabled = false;
			}
			bUIOpen = false;
			RefreshState(_1: true);
		});
	}

	public void OnReadyDemand()
	{
		PlayAnimation("Ready", _1: false);
		m_RaffleObjRoot.SetActiveSafely(_1: false);
	}

	public float OnReadyDemandAck(int _1)
	{
		if (_1 == 1)
		{
			m_ReadyObjRoot.SetActiveSafely(_1: true);
			return 0f;
		}
		m_ReadyObjRoot.SetActiveSafely(_1: false);
		return PlayAnimation("Ready_Back");
	}

	public void OnReadyDemandAckEnd()
	{
		m_ReadyObjRoot.SetActiveSafely(_1: false);
		m_RaffleObjRoot.SetActiveSafely(_1: true);
	}

	public float OnGetRwd(bool _1)
	{
		m_RaffleObjRoot.SetActiveSafely(_1: false);
		float num = 0f;
		if (_1)
		{
			num = PlayAnimation("Raffles2");
			m_Raffle2ObjRoot.SetActiveSafely(_1: true);
		}
		else
		{
			num = PlayAnimation("Raffles1");
			m_Raffle1ObjRoot.SetActiveSafely(_1: true);
		}
		return num;
	}

	public void OnGetRwdShowEnd(bool _1)
	{
		if (_1)
		{
			m_BonusSSRObjRoot.SetActiveSafely(_1: true);
		}
		else
		{
			m_BonusSRObjRoot.SetActiveSafely(_1: true);
		}
	}

	public void OnGetRwdEnd(bool _1)
	{
		PlayAnimation("End");
		if (_1)
		{
			m_BonusSSRObjRoot.SetActiveSafely(_1: false);
		}
		else
		{
			m_BonusSRObjRoot.SetActiveSafely(_1: false);
		}
	}

	public void ToState(ShrineState _1)
	{
		m_curState = _1;
		m_IdleObjRoot.SetActiveSafely(_1: false);
		m_RwdObjRoot.SetActiveSafely(_1: false);
		m_RaffleObjRoot.SetActiveSafely(_1: false);
		m_Raffle1ObjRoot.SetActiveSafely(_1: false);
		m_Raffle2ObjRoot.SetActiveSafely(_1: false);
		m_ReadyObjRoot.SetActiveSafely(_1: false);
		m_BonusSRObjRoot.SetActiveSafely(_1: false);
		m_BonusSSRObjRoot.SetActiveSafely(_1: false);
		int num = 0;
		if (m_curState == ShrineState.Work)
		{
			PlayAnimation(null);
			m_RaffleObjRoot.SetActiveSafely(_1: true);
			m_IdleObjRoot.SetActiveSafely(_1: true);
		}
		else if (m_curState == ShrineState.Concealment)
		{
			num = 1;
			PlayAnimation(null);
		}
		else if (m_curState == ShrineState.Demand)
		{
			PlayAnimation(null);
			m_IdleObjRoot.SetActiveSafely(_1: true);
		}
		else if (m_curState == ShrineState.DailyReward)
		{
			PlayAnimation(null);
			m_RaffleObjRoot.SetActiveSafely(_1: true);
			m_RwdObjRoot.SetActiveSafely(_1: true);
			m_IdleObjRoot.SetActiveSafely(_1: true);
		}
		else if (m_curState == ShrineState.None)
		{
			num = 1;
			PlayAnimation(null);
		}
		if (ChrObj != null)
		{
			CampCharMaterial component = ChrObj.GetComponent<CampCharMaterial>();
			if (component != null)
			{
				component.SwitchMat(num);
			}
		}
		if (m_hudUI != null)
		{
			m_hudUI.UpdateDialogHud();
			m_hudUI.StartShow(_1: false);
			if (m_curState == ShrineState.Work && m_ShrineHud == null && m_hudUI.m_CurShowHudObj != null)
			{
				m_ShrineHud = GameObjectUtility.AddControllerToGameObject<CampShrineHud>(m_hudUI.m_CurShowHudObj);
			}
		}
		if (CampMapTask.Instance.HudUITask != null)
		{
			CampMapTask.Instance.HudUITask.UpdatePopMsgList();
		}
	}

	public static ShrineState GetCurState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Shrine, _1: false))
		{
			return ShrineState.None;
		}
		if (GameStaticVar.gamePlayer == null)
		{
			return ShrineState.None;
		}
		return GameStaticVar.gamePlayer._0024Hwd();
	}

	public override void Update(float _1)
	{
		base.Update(_1);
		if (!bUIOpen)
		{
			m_fRefreshTimer += _1;
			if (m_fRefreshTimer > 5f)
			{
				RefreshState(_1: false);
				m_fRefreshTimer = 0f;
			}
		}
	}

	public override void OnCurShowHudSet()
	{
		if (m_hudUI != null)
		{
			m_ShrineHud = GameObjectUtility.AddControllerToGameObject<CampShrineHud>(m_hudUI.m_imgShrine);
			UpdateHudUI();
		}
	}

	private void UpdateHudUI()
	{
		if (m_ShrineHud != null)
		{
			float pg = (float)PlayerContext.GamePlayer._0024utD() / (float)PlayerContext.GamePlayer._0024kwd();
			m_ShrineHud.SetPg(pg);
		}
	}

	public void RefreshState(bool _1)
	{
		ShrineState curState = GetCurState();
		if (_1 || curState != m_curState)
		{
			ToState(curState);
		}
		if (curState == ShrineState.Work)
		{
			UpdateHudUI();
		}
	}
}
