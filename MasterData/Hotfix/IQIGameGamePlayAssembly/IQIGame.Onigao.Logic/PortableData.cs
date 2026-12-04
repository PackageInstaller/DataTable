using System.Collections.Generic;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class PortableData
{
	public int lv { get; set; }

	public List<int> parts { get; } = new List<int>();

	public PortableData()
	{
		lv = 1;
	}

	public PortableData(ItemPortablePOD pod)
	{
		SyncData(pod);
	}

	public void SyncData(ItemPortablePOD pod)
	{
		lv = pod.level;
		parts.Clear();
		parts.AddRange(pod.parts);
	}

	public ItemPortablePOD GeneratePOD()
	{
		ItemPortablePOD itemPortablePOD = new ItemPortablePOD();
		itemPortablePOD.level = lv;
		itemPortablePOD.parts.AddRange(parts);
		return itemPortablePOD;
	}
}
