using System.Collections.Generic;
using BlackJack.ProjectU.Drama;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class DramaContainer : MonoBehaviour
{
	private List<DramaSequenceAnimationWrap> _0024nBb;

	public void _0024nub(DramaSequenceAnimationWrap[] _1)
	{
		if (_0024nBb == null)
		{
			_0024nBb = new List<DramaSequenceAnimationWrap>();
		}
		_0024nBb.Clear();
		foreach (DramaSequenceAnimationWrap item in _1)
		{
			_0024nBb.Add(item);
		}
	}

	public void _0024Nub()
	{
		if (_0024nBb != null)
		{
			_0024nBb.Clear();
			_0024nBb = null;
		}
	}

	public DramaSequenceAnimationWrap _0024oub(string _1)
	{
		return _0024nBb.Find((DramaSequenceAnimationWrap dramaSequenceAnimationWrap) => dramaSequenceAnimationWrap != null && dramaSequenceAnimationWrap.gameObject.name == _1);
	}

	public void _0024Oub(string _1, DramaSequenceAnimationWrap _1)
	{
		if (!(_1 == null))
		{
			_0024nBb.Add(_1);
		}
	}

	private void OnDestroy()
	{
		_0024Nub();
	}
}
