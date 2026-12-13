using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ULRBoxDataContainerBase : IULRBoxDataContainerBase
{
	private ULRBoxDataSectionBase _0024WPb;

	public virtual void _0024RaD(ULRBoxDataSectionBase _1)
	{
		_0024WPb = _1;
	}

	public IEnumerable<ULRBoxInfo> _0024mdE()
	{
		return _0024WPb.Boxes.Values;
	}

	public ULRBoxInfo _0024MdE(int _1)
	{
		ULRBoxInfo value = null;
		if (!_0024WPb.Boxes.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public ULRBoxInfo _0024ndE(int _1, DateTime _1, bool _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024MdE(_1);
		if (uLRBoxInfo != null)
		{
			return uLRBoxInfo;
		}
		uLRBoxInfo = new ULRBoxInfo(_1, _1, _1);
		_0024WPb.Boxes.set_Item(uLRBoxInfo.BoxId, uLRBoxInfo);
		_0024WPb._0024scd();
		return uLRBoxInfo;
	}

	public void _0024NdE(int _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024MdE(_1);
		if (uLRBoxInfo != null && !uLRBoxInfo.ULRVersion)
		{
			uLRBoxInfo.ULRVersion = true;
			_0024WPb._0024scd();
		}
	}
}
