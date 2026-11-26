using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCOrnamentRecommendListSync : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class OrnamentRecommendList : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private uint? __pbn__heroId;

		[ProtoMember(1, Name = "hero_id")]
		public uint heroId
		{
			get
			{
				return __pbn__heroId.GetValueOrDefault();
			}
			set
			{
				__pbn__heroId = value;
			}
		}

		[ProtoMember(2, Name = "recommend_list")]
		public List<CSRepeatedUint32> recommendLists { get; } = new List<CSRepeatedUint32>();

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetHeroId(uint heroId)
		{
			if (!ProtoPoolBase.CheckDefault(heroId))
			{
				this.heroId = heroId;
			}
		}

		public bool ShouldSerializeHeroId()
		{
			return __pbn__heroId.HasValue;
		}

		public void ResetHeroId()
		{
			__pbn__heroId = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetHeroId();
			foreach (CSRepeatedUint32 recommendList in recommendLists)
			{
				if (recommendList != null)
				{
					ProtoFactory.Recycle(recommendList);
				}
			}
			recommendLists.Clear();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(2, Name = "data_list")]
	public List<OrnamentRecommendList> dataLists { get; } = new List<OrnamentRecommendList>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (OrnamentRecommendList dataList in dataLists)
		{
			if (dataList != null)
			{
				ProtoFactory.Recycle(dataList);
			}
		}
		dataLists.Clear();
	}
}
