using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class DnaBase
{
	[SerializeField]
	protected int dnaTypeHash;

	public virtual int Count { get; }

	public virtual float[] Values { get; set; }

	public virtual string[] Names { get; }

	public virtual int DNATypeHash
	{
		get
		{
			if (dnaTypeHash == 0)
			{
				dnaTypeHash = AvatarUtils.StringToHash(GetType().Name);
			}
			return dnaTypeHash;
		}
		set
		{
			dnaTypeHash = value;
		}
	}

	public virtual float GetValue(int idx)
	{
		return 0f;
	}

	public virtual void SetValue(int idx, float value)
	{
	}
}
