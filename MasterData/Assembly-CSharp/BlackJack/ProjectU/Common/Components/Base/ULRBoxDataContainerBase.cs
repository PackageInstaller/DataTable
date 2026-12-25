using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ULRBoxDataContainerBase : IULRBoxDataContainerBase
{
	private ULRBoxDataSectionBase _0024Ptb;

	public virtual void _0024sgD(ULRBoxDataSectionBase p1)
	{
		_0024Ptb = p1;
	}

	public IEnumerable<ULRBoxInfo> _0024uLE()
	{
		return _0024Ptb.Boxes.Values;
	}

	public ULRBoxInfo _0024ULE(int p1)
	{
		ULRBoxInfo value = null;
		if (!_0024Ptb.Boxes.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public ULRBoxInfo _0024vLE(int p1, DateTime p2, bool p3)
	{
		ULRBoxInfo uLRBoxInfo = _0024ULE(p1);
		if (uLRBoxInfo != null)
		{
			return uLRBoxInfo;
		}
		uLRBoxInfo = new ULRBoxInfo(p1, p2, p3);
		_0024Ptb.Boxes.set_Item(uLRBoxInfo.BoxId, uLRBoxInfo);
		_0024Ptb._0024wHd();
		return uLRBoxInfo;
	}

	public void _0024VLE(int p1)
	{
		ULRBoxInfo uLRBoxInfo = _0024ULE(p1);
		if (uLRBoxInfo != null && !uLRBoxInfo.ULRVersion)
		{
			uLRBoxInfo.ULRVersion = true;
			_0024Ptb._0024wHd();
		}
	}
}
