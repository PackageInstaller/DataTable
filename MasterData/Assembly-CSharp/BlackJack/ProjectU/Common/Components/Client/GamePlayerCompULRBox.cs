using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompULRBox : GamePlayerCompULRBoxBase, IGamePlayerCompULRBox, IGamePlayerCompULRBoxBase, IGamePlayerComp, IGamePlayerULRBoxBase, IGamePlayerULRBox
{
	private IULRBoxDataContainer _0024GDb;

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
		_0024GDb = _0024kPB()._0024imd() as IULRBoxDataContainer;
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		_0024Vlc();
		return true;
	}

	public IEnumerable<ULRBoxInfo> _0024gYd()
	{
		return _0024GDb._0024mdE();
	}

	public bool _0024GYd(int _1, int _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024GDb._0024MdE(_1);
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
			return m_compConditionBase._0024kkD(configDataULRBoxCardInfo.UnlockConds, out _2);
		}
		return true;
	}

	public bool _0024hYd(int _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024GDb._0024MdE(_1);
		if (uLRBoxInfo == null)
		{
			return false;
		}
		ConfigDataULRBoxOtherInfo configDataULRBoxOtherInfo = uLRBoxInfo._0024QMb();
		if (configDataULRBoxOtherInfo == null || configDataULRBoxOtherInfo.UnlockHeadFrame <= 0)
		{
			return false;
		}
		return m_compBasicCtxBase._0024DED().Contains(configDataULRBoxOtherInfo.UnlockHeadFrame);
	}

	public int _0024HYd(int _1)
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
