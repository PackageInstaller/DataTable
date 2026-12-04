using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class BaseDynMainCityEntity
{
	public abstract int id { get; }

	public abstract int mcid { get; }

	public abstract int mapUIEntityCid { get; }

	public abstract IReadOnlyList<int> offeredQuests { get; }

	public Vector3Logic position { get; protected set; }

	public IQIGame.Onigao.Framework.Vector3Int dirEuler { get; protected set; }

	public Quaternion rotation { get; protected set; }

	public virtual void UpdatePos(Vector3 unityPos)
	{
		position = GameMathUtil.UnityPos2LogicPos(unityPos);
	}

	public void ClientSetDir(Vector3 unityEuler)
	{
		ClientSetDir(new IQIGame.Onigao.Framework.Vector3Int(Mathf.RoundToInt(unityEuler.x), Mathf.RoundToInt(unityEuler.y), Mathf.RoundToInt(unityEuler.z)));
	}

	public void ClientSetDir(IQIGame.Onigao.Framework.Vector3Int v)
	{
		dirEuler = v;
		rotation = Quaternion.Euler(dirEuler.x, dirEuler.y, dirEuler.z);
	}
}
