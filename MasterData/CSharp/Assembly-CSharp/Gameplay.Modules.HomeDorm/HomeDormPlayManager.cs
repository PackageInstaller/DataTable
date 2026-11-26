using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;

namespace Gameplay.Modules.HomeDorm;

public class HomeDormPlayManager : BasePlay
{
	public Dictionary<Type, BaseHomeDormPlayCtrl> baseHomeDormPlayCtrlDic { get; private set; }

	protected override void OnCreate()
	{
		baseHomeDormPlayCtrlDic = new Dictionary<Type, BaseHomeDormPlayCtrl>();
	}

	protected override void OnDispose()
	{
		baseHomeDormPlayCtrlDic.Clear();
		baseHomeDormPlayCtrlDic = null;
	}

	public BaseHomeDormPlayCtrl GetAddDormPlayCtrl(Type type)
	{
		if (!baseHomeDormPlayCtrlDic.TryGetValue(type, out var value))
		{
			value = new HomeDormWipePlayCtrl();
			baseHomeDormPlayCtrlDic.Add(value.GetType(), value);
		}
		return value;
	}

	public void RemoveDormPlayCtrl(Type type)
	{
		if (baseHomeDormPlayCtrlDic.ContainsKey(type))
		{
			baseHomeDormPlayCtrlDic.Remove(type);
		}
	}
}
