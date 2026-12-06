using System;
using System.Collections.Generic;
using Animancer;
using UnityEngine;

namespace AnimancerFSM.Framework;

[Serializable]
public sealed class TransitionEntry
{
	[SerializeField]
	private string _tag;

	[SerializeField]
	private float speed = 1f;

	[SerializeReference]
	private ITransitionDetailed _transition;

	public string Tag => _tag;

	public ITransitionDetailed Transition => _transition;

	public float Speed => speed;

	private static IEnumerable<string> JLEBBJHJJIM()
	{
		return Enum.GetNames(typeof(BBPFHOBFALL));
	}

	public TransitionEntry(string LCHEENAAGGA, ITransitionDetailed HEHGOKEBIPF)
	{
		_tag = LCHEENAAGGA;
		_transition = HEHGOKEBIPF;
	}
}
