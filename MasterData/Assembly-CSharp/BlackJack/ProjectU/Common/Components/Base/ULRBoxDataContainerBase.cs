using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ULRBoxDataContainerBase : IULRBoxDataContainerBase
{
	private ULRBoxDataSectionBase _0024tSb;

	public virtual void _0024qfD(ULRBoxDataSectionBase _1)
	{
		_0024tSb = _1;
	}

	public IEnumerable<ULRBoxInfo> _0024CKE()
	{
		return _0024tSb.Boxes.Values;
	}

	public ULRBoxInfo _0024dKE(int _1)
	{
		ULRBoxInfo value = null;
		if (!_0024tSb.Boxes.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public ULRBoxInfo _0024DKE(int _1, DateTime _1, bool _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024dKE(_1);
		if (uLRBoxInfo != null)
		{
			return uLRBoxInfo;
		}
		uLRBoxInfo = new ULRBoxInfo(_1, _1, _1);
		_0024tSb.Boxes.set_Item(uLRBoxInfo.BoxId, uLRBoxInfo);
		_0024tSb._0024uGd();
		return uLRBoxInfo;
	}

	public void _0024eKE(int _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024dKE(_1);
		if (uLRBoxInfo != null && !uLRBoxInfo.ULRVersion)
		{
			uLRBoxInfo.ULRVersion = true;
			_0024tSb._0024uGd();
		}
	}
}
