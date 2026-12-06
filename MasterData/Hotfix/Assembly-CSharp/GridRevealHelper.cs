using System.Collections.Generic;
using UnityEngine;

public class GridRevealHelper : MonoBehaviour
{
	public struct CHOBACDFJOM
	{
		public IReadOnlyList<Vector3> IKKDMMPBHEL;

		public Color IMIFCBNKEDE;

		public float OKNBEHEGOIA;
	}

	public readonly List<CHOBACDFJOM> RevealGirdInfo = new List<CHOBACDFJOM>(16);

	private void Awake()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	private void Update()
	{
		foreach (CHOBACDFJOM item in RevealGirdInfo)
		{
			Vector3 vector = Vector3.up * (0.5f + item.OKNBEHEGOIA * 0.2f);
			Debug.DrawLine(item.IKKDMMPBHEL.get_Item(0) + vector, item.IKKDMMPBHEL.get_Item(1) + vector, item.IMIFCBNKEDE);
			Debug.DrawLine(item.IKKDMMPBHEL.get_Item(1) + vector, item.IKKDMMPBHEL.get_Item(2) + vector, item.IMIFCBNKEDE);
			Debug.DrawLine(item.IKKDMMPBHEL.get_Item(2) + vector, item.IKKDMMPBHEL.get_Item(3) + vector, item.IMIFCBNKEDE);
			Debug.DrawLine(item.IKKDMMPBHEL.get_Item(3) + vector, item.IKKDMMPBHEL.get_Item(0) + vector, item.IMIFCBNKEDE);
			Debug.DrawLine(item.IKKDMMPBHEL.get_Item(0) + vector, item.IKKDMMPBHEL.get_Item(2) + vector, item.IMIFCBNKEDE);
			Debug.DrawLine(item.IKKDMMPBHEL.get_Item(1) + vector, item.IKKDMMPBHEL.get_Item(3) + vector, item.IMIFCBNKEDE);
		}
	}
}
