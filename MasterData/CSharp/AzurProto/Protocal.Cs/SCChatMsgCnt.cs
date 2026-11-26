using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatMsgCnt : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class MsgIDCnt : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__id;

		private uint? __pbn__cnt;

		[ProtoMember(1, Name = "id")]
		public uint id
		{
			get
			{
				return __pbn__id.GetValueOrDefault();
			}
			set
			{
				__pbn__id = value;
			}
		}

		[ProtoMember(2, Name = "cnt")]
		public uint cnt
		{
			get
			{
				return __pbn__cnt.GetValueOrDefault();
			}
			set
			{
				__pbn__cnt = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetId(uint id)
		{
			if (!ProtoPoolBase.CheckDefault(id))
			{
				this.id = id;
			}
		}

		public bool ShouldSerializeId()
		{
			return __pbn__id.HasValue;
		}

		public void ResetId()
		{
			__pbn__id = null;
		}

		public void SetCnt(uint cnt)
		{
			if (!ProtoPoolBase.CheckDefault(cnt))
			{
				this.cnt = cnt;
			}
		}

		public bool ShouldSerializeCnt()
		{
			return __pbn__cnt.HasValue;
		}

		public void ResetCnt()
		{
			__pbn__cnt = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetId();
			ResetCnt();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "msg_list")]
	public List<MsgIDCnt> msgLists { get; } = new List<MsgIDCnt>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MsgIDCnt msgList in msgLists)
		{
			if (msgList != null)
			{
				ProtoFactory.Recycle(msgList);
			}
		}
		msgLists.Clear();
	}
}
