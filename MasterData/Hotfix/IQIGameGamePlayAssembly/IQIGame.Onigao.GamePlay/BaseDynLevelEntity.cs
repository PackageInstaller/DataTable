using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseDynLevelEntity : IDisposable
{
	public int id { get; protected set; }

	public abstract int mcid { get; }

	public abstract int mapSymbolCid { get; }

	public abstract IReadOnlyList<int> offeredQuests { get; }

	public float x { get; protected set; }

	public float y { get; protected set; }

	public float z { get; protected set; }

	public int dirEuler { get; protected set; }

	public virtual bool isIgnoreGroundAdjust => true;

	public virtual void UpdatePos(float x, float y, float z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public virtual void Dispose()
	{
	}
}
