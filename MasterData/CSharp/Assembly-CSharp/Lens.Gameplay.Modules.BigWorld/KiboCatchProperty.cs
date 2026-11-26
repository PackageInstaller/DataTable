using Azur.Gameplay.Table;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboCatchProperty : BaseProperty
{
	public enum KiboCatchStatus
	{
		NoAim,
		EnterAim,
		Aim,
		ExitAim,
		Shoot
	}

	public enum BulletFiringActionType
	{
		NoAnim,
		Left,
		Right,
		OldGround,
		OldHang
	}

	private bool m_isEnable;

	private bool m_isCreate;

	private int m_cardType = -1;

	private int m_mediaPackId = -1;

	private KiboCatchStatus m_kiboCatchStatus;

	private EffectShowOrHideArgs m_effectShowOrHideArgs;

	private Transform catchCardCenter;

	public int cardType => m_cardType;

	public override void Initialize(AliveData data)
	{
		base.Initialize(data);
		m_effectShowOrHideArgs = ClassManager.Get<EffectShowOrHideArgs>();
	}

	public void CreateCard()
	{
		m_isCreate = true;
		m_mediaPackId = MediaPackUtility.MediaPackPlay(TDPetCatchitemTable.GetPetCatchitem(m_cardType).catchCardEffectMediaPackName, entityHandle, -1, EEffectBindType.Local, "CatchCardCenter", EEffectRotateType.BindPoint, Vector3.zero, Vector3.zero, Vector3.one);
	}

	public void DeleteCard()
	{
		if (m_mediaPackId != -1)
		{
			MediaPackUtility.MediaPackRemove(entityHandle, m_mediaPackId);
			m_mediaPackId = -1;
		}
	}

	public void SetCardType(int cardType)
	{
		if (m_cardType != cardType)
		{
			m_cardType = cardType;
			if (m_isCreate)
			{
				DeleteCard();
				CreateCard();
			}
			else
			{
				CreateCard();
				SetCardEnable(enable: false);
			}
		}
	}

	public void SetCatchCardCenter(Transform catchCardCenter)
	{
		this.catchCardCenter = catchCardCenter;
	}

	public void SetCardPosition(Vector3 targetPosition, float followSpeed, bool useLerp)
	{
		if (catchCardCenter != null)
		{
			catchCardCenter.position = (useLerp ? Vector3.Lerp(catchCardCenter.position, targetPosition, followSpeed * aliveData.deltaTime) : targetPosition);
		}
	}

	public void SetCardEnable(bool enable)
	{
		m_isEnable = enable;
		m_effectShowOrHideArgs.effectId = m_mediaPackId;
		m_effectShowOrHideArgs.isShow = enable;
		entityHandle.entity.Transmit(ETransmitType.ShowOrHideEffect, m_effectShowOrHideArgs);
	}

	public void ClearCard()
	{
		DeleteCard();
		m_cardType = -1;
		m_mediaPackId = -1;
		m_isCreate = false;
		m_isEnable = false;
	}

	public bool GetCardEnable()
	{
		return m_isEnable;
	}

	public bool GetCardIsCreate()
	{
		return m_isCreate;
	}

	public KiboCatchStatus GetKiboCatchStatus()
	{
		return m_kiboCatchStatus;
	}

	public void SetKiboCatchStatus(KiboCatchStatus status)
	{
		m_kiboCatchStatus = status;
	}

	public override void OnReset()
	{
		base.OnReset();
		DeleteCard();
		ClassManager.Free(m_effectShowOrHideArgs);
		m_effectShowOrHideArgs = null;
		catchCardCenter = null;
		m_kiboCatchStatus = KiboCatchStatus.NoAim;
		m_cardType = -1;
		m_mediaPackId = -1;
		m_isCreate = false;
		m_isEnable = false;
	}
}
