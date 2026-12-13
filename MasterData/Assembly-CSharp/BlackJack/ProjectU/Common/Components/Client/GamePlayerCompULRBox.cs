using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompULRBox : GamePlayerCompULRBoxBase, IGamePlayerCompULRBox, IGamePlayerCompULRBoxBase, IGamePlayerComp, IGamePlayerULRBoxBase, IGamePlayerULRBox
{
	private IULRBoxDataContainer _0024EFb;

	public GamePlayerCompULRBox(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024EFb = _0024fQB()._0024lQd() as IULRBoxDataContainer;
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024mpc();
		return true;
	}

	public IEnumerable<ULRBoxInfo> _0024DDD()
	{
		return _0024EFb._0024CKE();
	}

	public bool _0024eDD(int _1, int _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024EFb._0024dKE(_1);
		if (uLRBoxInfo == null)
		{
			return false;
		}
		if (!uLRBoxInfo.BoxConf.BoxCardId.Contains(_1))
		{
			return false;
		}
		ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(_1);
		if (configDataULRBoxCardInfo == null)
		{
			return false;
		}
		int _2;
		if (configDataULRBoxCardInfo.UnlockConds.Count > 0)
		{
			return m_compConditionBase._0024aPD(configDataULRBoxCardInfo.UnlockConds, out _2);
		}
		return true;
	}

	public bool _0024EDD(int _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024EFb._0024dKE(_1);
		if (uLRBoxInfo == null)
		{
			return false;
		}
		ConfigDataULRBoxOtherInfo configDataULRBoxOtherInfo = uLRBoxInfo._0024uMb();
		if (configDataULRBoxOtherInfo == null || configDataULRBoxOtherInfo.UnlockHeadFrame <= 0)
		{
			return false;
		}
		return m_compBasicCtxBase._0024cJD().Contains(configDataULRBoxOtherInfo.UnlockHeadFrame);
	}

	public int _0024fDD(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataULRBoxInfo> item in ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo())
		{
			ConfigDataULRBoxInfo value = item.Value;
			foreach (int item2 in value.BoxCardId)
			{
				ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(item2);
				if (configDataULRBoxCardInfo != null && configDataULRBoxCardInfo.CharId == _1)
				{
					return value.ID;
				}
			}
		}
		return 0;
	}
}
