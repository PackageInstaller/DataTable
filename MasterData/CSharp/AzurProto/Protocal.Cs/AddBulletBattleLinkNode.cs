using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AddBulletBattleLinkNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uid;

	private ulong? __pbn__bulletUid;

	[ProtoMember(1, Name = "uid")]
	public ulong uid
	{
		get
		{
			return __pbn__uid.GetValueOrDefault();
		}
		set
		{
			__pbn__uid = value;
		}
	}

	[ProtoMember(2, Name = "bullet_uid")]
	public ulong bulletUid
	{
		get
		{
			return __pbn__bulletUid.GetValueOrDefault();
		}
		set
		{
			__pbn__bulletUid = value;
		}
	}

	[ProtoMember(3, Name = "node")]
	public BattleLinkNode node { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUid(ulong uid)
	{
		if (!ProtoPoolBase.CheckDefault(uid))
		{
			this.uid = uid;
		}
	}

	public bool ShouldSerializeUid()
	{
		return __pbn__uid.HasValue;
	}

	public void ResetUid()
	{
		__pbn__uid = null;
	}

	public void SetBulletUid(ulong bulletUid)
	{
		if (!ProtoPoolBase.CheckDefault(bulletUid))
		{
			this.bulletUid = bulletUid;
		}
	}

	public bool ShouldSerializeBulletUid()
	{
		return __pbn__bulletUid.HasValue;
	}

	public void ResetBulletUid()
	{
		__pbn__bulletUid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUid();
		ResetBulletUid();
		if (node != null)
		{
			ProtoFactory.Recycle(node);
			node = null;
		}
	}
}
