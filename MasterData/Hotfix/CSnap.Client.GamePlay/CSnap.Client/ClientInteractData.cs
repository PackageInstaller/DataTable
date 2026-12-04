using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class ClientInteractData : IResetable
{
	public string UId;

	public int ClientInteractId;

	public ClientInteractInstance InstanceXls;

	public Vector3 Center;

	public Vector3 Scale;

	public Quaternion Rotation;

	public void Init(World _world, string _uid, int _instanceId, Vector3 _center, Vector3 _size, Quaternion _rotation)
	{
		UId = _uid;
		ClientInteractId = _instanceId;
		Center = _center;
		Scale = _size;
		Rotation = _rotation;
		InstanceXls = _world?.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables().TbClientInteractInstance.Get(_instanceId);
	}

	public EClientInteractAudioTag GetAudioTag()
	{
		if (InstanceXls == null)
		{
			return EClientInteractAudioTag.None;
		}
		if (1 == InstanceXls.AudioTag)
		{
			return EClientInteractAudioTag.InRoom;
		}
		return EClientInteractAudioTag.None;
	}

	public void Reset()
	{
		ClientInteractId = -1;
		InstanceXls = null;
	}
}
