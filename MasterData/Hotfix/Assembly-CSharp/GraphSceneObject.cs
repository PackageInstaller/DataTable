using System;
using Framework.Helper;
using UnityEngine;

[Serializable]
public class GraphSceneObject
{
	[SerializeField]
	private string _name;

	public GameObject Value
	{
		get
		{
			if (!MonoSingleton<DDGMgr>.Valid())
			{
				return null;
			}
			return MonoSingleton<DDGMgr>.Get().GetNodeObject(_name);
		}
		set
		{
			if (Application.isPlaying || !MonoSingleton<DDGMgr>.Valid())
			{
				return;
			}
			if (value != null)
			{
				if (MonoSingleton<DDGMgr>.Get().SetNodeObject(value))
				{
					_name = value.name;
				}
				else
				{
					_name = string.Empty;
				}
			}
			else
			{
				_name = string.Empty;
			}
		}
	}
}
