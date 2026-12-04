using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class ItemPortableData : ItemData
{
	public List<int> parts { get; private set; }

	public int level { get; private set; }

	public bool view { get; set; }

	public override uint MaxStore => 30u;

	protected override void OnSync(ItemPOD pod)
	{
		Sync(pod.portableData);
	}

	public ItemPortableData Sync(ItemPortablePOD pod)
	{
		level = pod.level;
		parts = pod.parts;
		view = pod.view;
		return this;
	}

	protected override void OnClear()
	{
		level = 0;
		parts = null;
		view = false;
	}

	public new static ItemPortableData NewFromPool()
	{
		return ClassPool.Get<ItemPortableData>();
	}
}
