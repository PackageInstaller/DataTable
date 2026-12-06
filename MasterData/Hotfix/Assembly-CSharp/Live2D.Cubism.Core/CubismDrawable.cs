using System.Runtime.CompilerServices;
using UnityEngine;

namespace Live2D.Cubism.Core;

[NLAINGLDMNF]
public sealed class CubismDrawable : MonoBehaviour
{
	[CompilerGenerated]
	private OKMLDIBBGLO ELKGEKMDPGP__BackingField;

	[SerializeField]
	[HideInInspector]
	private int _unmanagedIndex = -1;

	private OKMLDIBBGLO MLKDBHPEKJA
	{
		[CompilerGenerated]
		get
		{
			return ELKGEKMDPGP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ELKGEKMDPGP__BackingField = value;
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

	public string BJHIGAPDGBP => MLKDBHPEKJA.AILLJFKNAEJ[KGAPEMOHGCN];

	public int JAOMCICNOFC => MLKDBHPEKJA.POJLLMFKEFN.JOKJKBCBJAG(KGAPEMOHGCN);

	public CubismDrawable[] GOIOPMDHAJD
	{
		get
		{
			CubismDrawable[] array = this.EJMBEPBDDBH(HIMFFDNFCAL: true).IEDCKKJPOEK;
			OKNNBHKDIEB oKNNBHKDIEB = MLKDBHPEKJA.DINKIDBGNEP;
			OKNNBHKDIEB[] array2 = MLKDBHPEKJA.GOIOPMDHAJD;
			CubismDrawable[] array3 = new CubismDrawable[oKNNBHKDIEB.JOKJKBCBJAG(KGAPEMOHGCN)];
			for (int i = 0; i < array3.Length; i++)
			{
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].KGAPEMOHGCN == array2[KGAPEMOHGCN].JOKJKBCBJAG(i))
					{
						array3[i] = array[j];
						break;
					}
				}
			}
			return array3;
		}
	}

	public Vector3[] NILBILDENEF
	{
		get
		{
			OKNNBHKDIEB oKNNBHKDIEB = MLKDBHPEKJA.BMCPMDKNFKH;
			KPCLOGKDKNK[] array = MLKDBHPEKJA.NILBILDENEF;
			Vector3[] array2 = new Vector3[oKNNBHKDIEB.JOKJKBCBJAG(KGAPEMOHGCN)];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new Vector3(array[KGAPEMOHGCN].JOKJKBCBJAG(i * 2), array[KGAPEMOHGCN].JOKJKBCBJAG(i * 2 + 1));
			}
			return array2;
		}
	}

	public Vector2[] HJCOMFHBJJF
	{
		get
		{
			OKNNBHKDIEB oKNNBHKDIEB = MLKDBHPEKJA.BMCPMDKNFKH;
			KPCLOGKDKNK[] array = MLKDBHPEKJA.HJCOMFHBJJF;
			Vector2[] array2 = new Vector2[oKNNBHKDIEB.JOKJKBCBJAG(KGAPEMOHGCN)];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new Vector2(array[KGAPEMOHGCN].JOKJKBCBJAG(i * 2), array[KGAPEMOHGCN].JOKJKBCBJAG(i * 2 + 1));
			}
			return array2;
		}
	}

	public int[] HJGEGCDHKEF
	{
		get
		{
			OKNNBHKDIEB oKNNBHKDIEB = MLKDBHPEKJA.MLBMJBCGEHM;
			LKJEDNAMHLJ[] array = MLKDBHPEKJA.HJGEGCDHKEF;
			int[] array2 = new int[oKNNBHKDIEB.JOKJKBCBJAG(KGAPEMOHGCN)];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = array[KGAPEMOHGCN].JOKJKBCBJAG(i);
			}
			return array2;
		}
	}

	public bool NFIBKKDNIBK => GNCIIDCCPBA.MHINOHDLEGA(MLKDBHPEKJA.PGILLBMIDBA.JOKJKBCBJAG(KGAPEMOHGCN));

	public bool MCJBFOBBBLL => MLKDBHPEKJA.DINKIDBGNEP.JOKJKBCBJAG(KGAPEMOHGCN) > 0;

	public bool LNAODKMBPJD => GNCIIDCCPBA.AEIEFLEEJCK(MLKDBHPEKJA.PGILLBMIDBA.JOKJKBCBJAG(KGAPEMOHGCN));

	public bool IEFGMODBAAD => GNCIIDCCPBA.FINGAODGLEP(MLKDBHPEKJA.PGILLBMIDBA.JOKJKBCBJAG(KGAPEMOHGCN));

	public bool NJDCIEIIACL => GNCIIDCCPBA.DJMCPHKCHEO(MLKDBHPEKJA.PGILLBMIDBA.JOKJKBCBJAG(KGAPEMOHGCN));

	internal static GameObject JEGMBBLAHFC(JJJEONFDBOC MNIJCHDOADL)
	{
		GameObject gameObject = new GameObject("Drawables");
		CubismDrawable[] array = new CubismDrawable[MNIJCHDOADL.IEDCKKJPOEK.PLOJGEPEHHL];
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject2 = new GameObject();
			array[i] = gameObject2.AddComponent<CubismDrawable>();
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
	}

	internal void CFJCDKOALEN(JJJEONFDBOC MNIJCHDOADL)
	{
		MLKDBHPEKJA = MNIJCHDOADL.IEDCKKJPOEK;
	}
}
