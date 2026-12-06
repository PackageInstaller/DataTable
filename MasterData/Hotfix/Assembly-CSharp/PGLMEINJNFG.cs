using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PGLMEINJNFG<T> : global::BCKJFMNOOGA<T> where T : UnityEngine.Object
{
	[CompilerGenerated]
	private sealed class HEDBHLKACGO
	{
		public T _assetObject;

		public Transform root;

		internal T BKCCEEPOPLL()
		{
			return UnityEngine.Object.Instantiate(_assetObject, root);
		}

		public HEDBHLKACGO()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	protected Transform OCJJGAOBAFC;

	protected T NCBECPFNNFA;

	protected override void JDFEKNLEHBK()
	{
		for (int i = 0; i < JPBAIFDJLKK.Count; i++)
		{
			UnityEngine.Object.Destroy(JPBAIFDJLKK.get_Item(i));
		}
		CKABOMNFOLJ.DEAGFOOGAHP(NCBECPFNNFA);
	}

	public PGLMEINJNFG(T BHOEHIHLOLK, int OKIHDECNDKB, int AOMCFPFOEJK, Transform IIHMKDNGOAA)
	{
		HEDBHLKACGO CS_0024_003C_003E8__locals6 = new HEDBHLKACGO();
		CS_0024_003C_003E8__locals6._assetObject = BHOEHIHLOLK;
		CS_0024_003C_003E8__locals6.root = IIHMKDNGOAA;
		base._002Ector((Func<T>)(() => UnityEngine.Object.Instantiate(CS_0024_003C_003E8__locals6._assetObject, CS_0024_003C_003E8__locals6.root)), OKIHDECNDKB, AOMCFPFOEJK);
		NCBECPFNNFA = CS_0024_003C_003E8__locals6._assetObject;
		OCJJGAOBAFC = CS_0024_003C_003E8__locals6.root;
	}

	protected override void GDPEOOJLBDO(T GIANBBJADPH)
	{
		UnityEngine.Object.Destroy(GIANBBJADPH);
	}
}
