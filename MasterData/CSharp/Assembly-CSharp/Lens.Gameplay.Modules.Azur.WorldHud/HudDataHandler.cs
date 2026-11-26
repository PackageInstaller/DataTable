using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class HudDataHandler : IClass
{
	private HashSet<WorldHudDefine.EHudHideReason> m_hideReson = new HashSet<WorldHudDefine.EHudHideReason>();

	public Action<bool, int> onActiveChange;

	public Action<bool, int> onActiveExptAoiChange;

	public int Uuid { get; private set; }

	public WorldHudDefine.EWorldHudType HudType
	{
		get
		{
			if (!(HudConfig != null))
			{
				return WorldHudDefine.EWorldHudType.None;
			}
			return (WorldHudDefine.EWorldHudType)HudConfig.hudType;
		}
	}

	public int HudConfigId { get; private set; }

	public TDWorldHud HudConfig { get; private set; }

	public bool NeedHide => m_hideReson.Count > 0;

	public bool IsActiveExceptAoi
	{
		get
		{
			if (m_hideReson.Count != 0)
			{
				if (m_hideReson.Count == 1)
				{
					return m_hideReson.Contains(WorldHudDefine.EHudHideReason.OutOfAOI);
				}
				return false;
			}
			return true;
		}
	}

	public WorldHudDefine.IUserTokenData UserToken { get; private set; }

	public AttachInfo AttachedInfo { get; private set; }

	public bool LookAtCamera { get; private set; }

	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public virtual void OnReset()
	{
		onActiveChange = null;
		onActiveExptAoiChange = null;
		m_hideReson.Clear();
		AttachedInfo.Reset();
		Uuid = -1;
		HudConfigId = -1;
		if (UserToken is IClass)
		{
			ClassManager.Free((IClass)UserToken);
		}
		UserToken = null;
	}

	public virtual void Init(int uuid, WorldHudDefine.EWorldHudType hudType, WorldHudDefine.IUserTokenData userToken = null)
	{
		Uuid = uuid;
		UserToken = userToken;
	}

	public virtual void CollectHudInfo()
	{
	}

	public void SetVisible(bool visble, WorldHudDefine.EHudHideReason reason)
	{
		bool flag = m_hideReson.Count == 0;
		bool isActiveExceptAoi = IsActiveExceptAoi;
		if (visble)
		{
			m_hideReson.Remove(reason);
		}
		else
		{
			m_hideReson.Add(reason);
		}
		bool flag2 = m_hideReson.Count == 0;
		bool isActiveExceptAoi2 = IsActiveExceptAoi;
		if (flag != flag2)
		{
			onActiveChange?.Invoke(flag2, Uuid);
		}
		if (isActiveExceptAoi != isActiveExceptAoi2)
		{
			onActiveExptAoiChange?.Invoke(isActiveExceptAoi2, Uuid);
		}
	}

	public void SetAttacheInfo(AttachInfo attachInfo)
	{
		AttachedInfo = attachInfo;
	}

	public void SetLookAtCamera(bool loolAt)
	{
		LookAtCamera = loolAt;
	}

	public void SetUserToken(WorldHudDefine.IUserTokenData userToken)
	{
		if (userToken != UserToken)
		{
			if (UserToken != null && UserToken is IClass)
			{
				ClassManager.Free((IClass)UserToken);
			}
			UserToken = userToken;
		}
	}

	public void SetConfigId(int configId)
	{
		HudConfigId = configId;
		HudConfig = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(HudConfigId, showErrorTips: false);
	}

	public void UnRegisterSelf()
	{
		if (UserToken is IHudSysViewToken { owner: var owner })
		{
			AliveEntity aliveEntity = owner?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				using (CommonArgs commonArgs = ClassManager.Get<CommonArgs>())
				{
					commonArgs.SetValue("uuid", Uuid);
					aliveEntity.Transmit(ETransmitType.UnRegisterHud, commonArgs);
				}
			}
		}
		else
		{
			AzurWorld.HUDMgr.UnregisterHud(Uuid);
		}
	}
}
