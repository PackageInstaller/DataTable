using System.Collections.Generic;
using BlackJack.ProjectU.Drama;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class DramaContainer : MonoBehaviour
{
	private List<DramaSequenceAnimationWrap> _0024Kcb;

	public void _0024UUb(DramaSequenceAnimationWrap[] p1)
	{
		if (_0024Kcb == null)
		{
			_0024Kcb = new List<DramaSequenceAnimationWrap>();
		}
		_0024Kcb.Clear();
		foreach (DramaSequenceAnimationWrap item in p1)
		{
			_0024Kcb.Add(item);
		}
	}

	public void _0024vUb()
	{
		if (_0024Kcb != null)
		{
			_0024Kcb.Clear();
			_0024Kcb = null;
		}
	}

	public DramaSequenceAnimationWrap _0024VUb(string p1)
	{
		return _0024Kcb.Find((DramaSequenceAnimationWrap dramaSequenceAnimationWrap) => dramaSequenceAnimationWrap != null && dramaSequenceAnimationWrap.gameObject.name == p1);
	}

	public void _0024wUb(string p1, DramaSequenceAnimationWrap p2)
	{
		if (!(p2 == null))
		{
			_0024Kcb.Add(p2);
		}
	}

	private void OnDestroy()
	{
		_0024vUb();
	}
}
