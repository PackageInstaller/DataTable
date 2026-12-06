using System.Runtime.CompilerServices;
using UnityEngine;

namespace Live2D.Cubism.Core;

[NLAINGLDMNF]
public sealed class CubismParameter : MonoBehaviour
{
	[CompilerGenerated]
	private DPKBCBLAIHH EBNMPLBLIMG__BackingField;

	[HideInInspector]
	[SerializeField]
	private int _unmanagedIndex = -1;

	[HideInInspector]
	[SerializeField]
	public float Value;

	private DPKBCBLAIHH OLLIHGLJHPM
	{
		[CompilerGenerated]
		get
		{
			return EBNMPLBLIMG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EBNMPLBLIMG__BackingField = value;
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

	public string BJHIGAPDGBP => OLLIHGLJHPM.AILLJFKNAEJ[KGAPEMOHGCN];

	public float BHBCNBOLELE => OLLIHGLJHPM.EOGFPPEJMAP.JOKJKBCBJAG(KGAPEMOHGCN);

	public float NNHADHECPMA => OLLIHGLJHPM.IFCGIPHNEFI.JOKJKBCBJAG(KGAPEMOHGCN);

	public float EAJIPAJNGOG => OLLIHGLJHPM.EDHNLMOGFCD.JOKJKBCBJAG(KGAPEMOHGCN);

	internal static GameObject CLENDNKEDHP(JJJEONFDBOC MNIJCHDOADL)
	{
		GameObject gameObject = new GameObject("Parameters");
		CubismParameter[] array = new CubismParameter[MNIJCHDOADL.BJMDHBMDEPI.PLOJGEPEHHL];
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject2 = new GameObject();
			array[i] = gameObject2.AddComponent<CubismParameter>();
			array[i].transform.SetParent(gameObject.transform);
			array[i].Reset(MNIJCHDOADL, i);
		}
		return gameObject;
	}

	private void Reset(JJJEONFDBOC MNIJCHDOADL, int GHLCHLDIPKG)
	{
		CFJCDKOALEN(MNIJCHDOADL);
		KGAPEMOHGCN = GHLCHLDIPKG;
		name = BJHIGAPDGBP;
		Value = EAJIPAJNGOG;
	}

	internal void CFJCDKOALEN(JJJEONFDBOC MNIJCHDOADL)
	{
		OLLIHGLJHPM = MNIJCHDOADL.BJMDHBMDEPI;
	}
}
