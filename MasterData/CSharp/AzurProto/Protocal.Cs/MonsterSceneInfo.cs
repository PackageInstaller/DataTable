using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MonsterSceneInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__tarId;

	private EEntityScene? __pbn__scene;

	[ProtoMember(1, Name = "tar_id")]
	public ulong tarId
	{
		get
		{
			return __pbn__tarId.GetValueOrDefault();
		}
		set
		{
			__pbn__tarId = value;
		}
	}

	[ProtoMember(2, Name = "scene")]
	[DefaultValue(EEntityScene.None)]
	public EEntityScene scene
	{
		get
		{
			return __pbn__scene.GetValueOrDefault();
		}
		set
		{
			__pbn__scene = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTarId(ulong tarId)
	{
		if (!ProtoPoolBase.CheckDefault(tarId))
		{
			this.tarId = tarId;
		}
	}

	public bool ShouldSerializeTarId()
	{
		return __pbn__tarId.HasValue;
	}

	public void ResetTarId()
	{
		__pbn__tarId = null;
	}

	public void SetScene(EEntityScene scene)
	{
		if (!ProtoPoolBase.CheckDefault(in scene))
		{
			this.scene = scene;
		}
	}

	public bool ShouldSerializeScene()
	{
		return __pbn__scene.HasValue;
	}

	public void ResetScene()
	{
		__pbn__scene = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTarId();
		ResetScene();
	}
}
