using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElementSyncInfo : IClass
{
	public int elementTempId;

	public List<MyFloat> customFloat = new List<MyFloat>(1);

	public List<int> customExtralInts = new List<int>(1);

	public List<int> customInts = new List<int>(1);

	public List<string> customStrings = new List<string>(1);

	public uint objIndex { get; set; }

	public int version { get; set; }

	void IClass.OnReset()
	{
		customFloat.Clear();
		customInts.Clear();
		customExtralInts.Clear();
		customStrings.Clear();
	}
}
