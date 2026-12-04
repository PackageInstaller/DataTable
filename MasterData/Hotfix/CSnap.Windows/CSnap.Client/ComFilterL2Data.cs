using System.Collections.Generic;

namespace CSnap.Client;

public class ComFilterL2Data
{
	public int id;

	public ulong title;

	public bool isOn;

	public HashSet<int> Data = new HashSet<int>();

	public void SetIsOn(bool isOn)
	{
		this.isOn = isOn;
	}

	public ComFilterL2Data(int id, ulong title)
	{
		this.id = id;
		this.title = title;
	}
}
