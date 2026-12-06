using System.Runtime.CompilerServices;
using UnityEngine;

namespace Live2D.Cubism.Core;

[NLAINGLDMNF]
public sealed class CubismPart : MonoBehaviour
{
	[CompilerGenerated]
	private INJPMAFINFK LLIODMBMDLF__BackingField;

	[SerializeField]
	[HideInInspector]
	private int _unmanagedIndex = -1;

	[HideInInspector]
	[SerializeField]
	public float Opacity;

	private INJPMAFINFK EOKAMIEDDOL
	{
		[CompilerGenerated]
		get
		{
			return LLIODMBMDLF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LLIODMBMDLF__BackingField = value;
		}
	}

	internal int KGAPEMOHGCN
	{
		get
		{
			return _unmanagedIndex;
		}
		private set
		{
			_unmanagedIndex = value;
		}
	}

	public string BJHIGAPDGBP => EOKAMIEDDOL.AILLJFKNAEJ[KGAPEMOHGCN];

	private void Reset(JJJEONFDBOC MNIJCHDOADL, int GHLCHLDIPKG)
	{
		CFJCDKOALEN(MNIJCHDOADL);
		KGAPEMOHGCN = GHLCHLDIPKG;
		name = BJHIGAPDGBP;
		Opacity = EOKAMIEDDOL.MNIHCCLJFNH.JOKJKBCBJAG(GHLCHLDIPKG);
	}

	internal static GameObject BDLNFDDKMNG(JJJEONFDBOC MNIJCHDOADL)
	{
		GameObject gameObject = new GameObject("Parts");
		CubismPart[] array = new CubismPart[MNIJCHDOADL.PCKGGIMNNOC.PLOJGEPEHHL];
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject2 = new GameObject();
			array[i] = gameObject2.AddComponent<CubismPart>();
			array[i].transform.SetParent(gameObject.transform);
			array[i].Reset(MNIJCHDOADL, i);
		}
		return gameObject;
	}

	internal void CFJCDKOALEN(JJJEONFDBOC MNIJCHDOADL)
	{
		EOKAMIEDDOL = MNIJCHDOADL.PCKGGIMNNOC;
	}
}
