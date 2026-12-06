using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace WXB;

[AddComponentMenu("UI/SymbolLabel")]
[RequireComponent(typeof(RectTransform))]
public class SymbolLabel : SymbolText
{
	[CompilerGenerated]
	private sealed class MBBPKIDAEFA
	{
		public int endl;

		public SymbolLabel _003C_003E4__this;

		internal void FHFLGMJPJPE(IIHFENCJAGM nb)
		{
			nb.KADMGCKFHND = endl;
			_003C_003E4__this.GONMEHODAOP.AddLast(nb);
		}

		public MBBPKIDAEFA()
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

	[SerializeField]
	private int m_MaxElement = 30;

	public override string EFAOABPGIJN
	{
		set
		{
			throw new NotSupportedException("text");
		}
	}

	public int HIHKBMMPBEH
	{
		get
		{
			return m_MaxElement;
		}
		set
		{
			m_MaxElement = value;
		}
	}

	public override void SetLayoutDirty()
	{
		base.SetLayoutDirty();
		SetMaterialDirty();
		AOMLDOEEHOM();
		GNHPGAOAPGO = true;
		KCIDFJMDBCL = true;
	}

	protected override void Awake()
	{
		base.Awake();
		KCIDFJMDBCL = false;
	}

	protected override void EJNFPIPKOCA()
	{
	}

	public void KIPLBJAPPDH(string EFAOABPGIJN)
	{
		MBBPKIDAEFA CS_0024_003C_003E8__locals8 = new MBBPKIDAEFA();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		LinkedListNode<IIHFENCJAGM> last = GONMEHODAOP.Last;
		CS_0024_003C_003E8__locals8.endl = 0;
		if (last != null)
		{
			CS_0024_003C_003E8__locals8.endl = (int)last.Value.KADMGCKFHND;
			last = GONMEHODAOP.First;
			while (last != null && CS_0024_003C_003E8__locals8.endl - (int)last.Value.KADMGCKFHND >= HIHKBMMPBEH)
			{
				SymbolText.MHIJPGMPHFG(last.Value);
				GONMEHODAOP.RemoveFirst();
				last = GONMEHODAOP.First;
			}
		}
		int endl = CS_0024_003C_003E8__locals8.endl + 1;
		CS_0024_003C_003E8__locals8.endl = endl;
		SymbolText.FIPOPFMHMLB.Clear();
		IDHIIDONIOL.PHLAAPBMOEI(this, EFAOABPGIJN, IFLCPLKFJFF(), SymbolText.FIPOPFMHMLB, OBIOCJOMPKC);
		SymbolText.FIPOPFMHMLB.ForEach((IIHFENCJAGM nb) =>
		{
			nb.KADMGCKFHND = CS_0024_003C_003E8__locals8.endl;
			CS_0024_003C_003E8__locals8._003C_003E4__this.GONMEHODAOP.AddLast(nb);
		});
		SymbolText.FIPOPFMHMLB.BILBGGNPGLN().GGIOCLHMGOO(ODKPJDPIGOE: true);
		SymbolText.FIPOPFMHMLB.Clear();
		AOMLDOEEHOM();
		SetLayoutDirty();
	}
}
