using System.Collections.Generic;
using BlackJack.ProjectU.Drama;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class DramaContainer : MonoBehaviour
{
	private List<DramaSequenceAnimationWrap> _0024RZA;

	public void _0024Iub(DramaSequenceAnimationWrap[] _1)
	{
		if (_0024RZA == null)
		{
			_0024RZA = new List<DramaSequenceAnimationWrap>();
		}
		_0024RZA.Clear();
		foreach (DramaSequenceAnimationWrap item in _1)
		{
			_0024RZA.Add(item);
		}
	}

	public void _0024jub()
	{
		if (_0024RZA != null)
		{
			_0024RZA.Clear();
			_0024RZA = null;
		}
	}

	public DramaSequenceAnimationWrap _0024Jub(string _1)
	{
		return _0024RZA.Find((DramaSequenceAnimationWrap dramaSequenceAnimationWrap) => dramaSequenceAnimationWrap != null && dramaSequenceAnimationWrap.gameObject.name == _1);
	}

	public void _0024kub(string _1, DramaSequenceAnimationWrap _1)
	{
		if (!(_1 == null))
		{
			_0024RZA.Add(_1);
		}
	}

	private void OnDestroy()
	{
		_0024jub();
	}
}
