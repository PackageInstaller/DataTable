using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompULRBox : GamePlayerCompULRBoxBase, IGamePlayerCompULRBox, IGamePlayerCompULRBoxBase, IGamePlayerComp, IGamePlayerULRBoxBase, IGamePlayerULRBox
{
	private IULRBoxDataContainer _0024cgb;

	public GamePlayerCompULRBox(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024cgb = _0024NrB()._0024nRd() as IULRBoxDataContainer;
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024gqc();
		return true;
	}

	public IEnumerable<ULRBoxInfo> _0024FED()
	{
		return _0024cgb._0024uLE();
	}

	public bool _0024gED(int p1, int p2)
	{
		ULRBoxInfo uLRBoxInfo = _0024cgb._0024ULE(p1);
		if (uLRBoxInfo == null)
		{
			return false;
		}
		if (!uLRBoxInfo.BoxConf.BoxCardId.Contains(p2))
		{
			return false;
		}
		ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(p2);
		if (configDataULRBoxCardInfo == null)
		{
			return false;
		}
		int p3;
		if (configDataULRBoxCardInfo.UnlockConds.Count > 0)
		{
			return m_compConditionBase._0024cQD(configDataULRBoxCardInfo.UnlockConds, out p3);
		}
		return true;
	}

	public bool _0024GED(int p1)
	{
		ULRBoxInfo uLRBoxInfo = _0024cgb._0024ULE(p1);
		if (uLRBoxInfo == null)
		{
			return false;
		}
		ConfigDataULRBoxOtherInfo configDataULRBoxOtherInfo = uLRBoxInfo._0024aNb();
		if (configDataULRBoxOtherInfo == null || configDataULRBoxOtherInfo.UnlockHeadFrame <= 0)
		{
			return false;
		}
		return m_compBasicCtxBase._0024eKD().Contains(configDataULRBoxOtherInfo.UnlockHeadFrame);
	}

	public int _0024hED(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataULRBoxInfo> item in ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo())
		{
			ConfigDataULRBoxInfo value = item.Value;
			foreach (int item2 in value.BoxCardId)
			{
				ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(item2);
				if (configDataULRBoxCardInfo != null && configDataULRBoxCardInfo.CharId == p1)
				{
					return value.ID;
				}
			}
		}
		return 0;
	}
}
