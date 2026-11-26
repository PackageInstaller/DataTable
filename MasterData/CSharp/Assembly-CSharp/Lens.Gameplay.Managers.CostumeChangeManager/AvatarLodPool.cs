using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class AvatarLodPool
{
	private class Item
	{
		private static Item s_item = new Item();

		private Item nextItem;

		public AvatarLod lodValue;

		public int interval;

		public static Item next
		{
			get
			{
				Item item = s_item.nextItem;
				if (item == null)
				{
					item = new Item();
				}
				else
				{
					s_item.nextItem = item.nextItem;
					item.nextItem = null;
				}
				return item;
			}
		}

		public static void Reset()
		{
			s_item.nextItem = null;
		}

		public void Free(bool isRelease)
		{
			if (isRelease)
			{
				lodValue?.Dispose();
			}
			interval = 0;
			lodValue = null;
			nextItem = s_item.nextItem;
			s_item.nextItem = this;
		}
	}

	private static List<AvatarLodPool> s_collector;

	private Dictionary<PartAsset.LodLv, Item> m_dic = new Dictionary<PartAsset.LodLv, Item>();

	static AvatarLodPool()
	{
		s_collector = new List<AvatarLodPool>();
		StartUpdateLoop().Forget();
	}

	private static async UniTaskVoid StartUpdateLoop()
	{
		List<PartAsset.LodLv> list = new List<PartAsset.LodLv>();
		while (Application.isPlaying)
		{
			await UniTask.Delay(1000);
			foreach (AvatarLodPool item in s_collector)
			{
				list.Clear();
				foreach (KeyValuePair<PartAsset.LodLv, Item> item2 in item.m_dic)
				{
					item2.Value.interval--;
					if (item2.Value.interval <= 0)
					{
						item2.Value.Free(isRelease: true);
						list.Add(item2.Key);
					}
				}
				foreach (PartAsset.LodLv item3 in list)
				{
					item.m_dic.Remove(item3);
				}
			}
		}
	}

	public AvatarLodPool()
	{
		s_collector.Add(this);
	}

	public bool Get(PartAsset.LodLv lodLv, out AvatarLod lod)
	{
		bool result = m_dic.Remove(lodLv, out var value);
		lod = value?.lodValue;
		value?.Free(isRelease: false);
		return result;
	}

	public void Put(PartAsset.LodLv lodLv, AvatarLod lod)
	{
		Item next = Item.next;
		next.lodValue = lod;
		next.interval = 10;
		m_dic.Add(lodLv, next);
	}

	public void Dispose()
	{
		foreach (KeyValuePair<PartAsset.LodLv, Item> item in m_dic)
		{
			item.Value.Free(isRelease: true);
		}
		m_dic.Clear();
		s_collector.Remove(this);
		if (s_collector.Count == 0)
		{
			Item.Reset();
		}
	}
}
