using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Sprites;
using UnityEngine.UI;
using WXB;

public class DFFIGFFNPIC
{
	public abstract class DFFIIHKLOJI
	{
		private Rect GKAHJNLDKJF;

		public IIHFENCJAGM NMHIDLMLBHE;

		[CompilerGenerated]
		private NIHBKMJAKPI LAOKINKGIMJ__BackingField;

		[CompilerGenerated]
		private int LFMEBBHJNDO__BackingField;

		public Rect ODKMBEEDKME
		{
			get
			{
				return GKAHJNLDKJF;
			}
			set
			{
				GKAHJNLDKJF = value;
			}
		}

		public NIHBKMJAKPI ODKPJDPIGOE
		{
			[CompilerGenerated]
			get
			{
				return LAOKINKGIMJ__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				LAOKINKGIMJ__BackingField = value;
			}
		}

		public virtual bool EKGOKKIKPIJ
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public int HGFFMDKAACO
		{
			[CompilerGenerated]
			get
			{
				return LFMEBBHJNDO__BackingField;
			}
			[CompilerGenerated]
			set
			{
				LFMEBBHJNDO__BackingField = value;
			}
		}

		protected CKCADBKLFPD OCFDEGFMFBN
		{
			get
			{
				if (NMHIDLMLBHE.OCFDEGFMFBN != CKCADBKLFPD.Default)
				{
					return NMHIDLMLBHE.OCFDEGFMFBN;
				}
				return NMHIDLMLBHE.AGFOOEIJDHF.OCFDEGFMFBN;
			}
		}

		public override string ToString()
		{
			return $"rect:{GKAHJNLDKJF}";
		}

		public virtual void GHGEBEFDNCB(float MGKACLJINJA)
		{
		}

		public virtual Vector2 DKFBMMPDLDD(float BNGLJAPHDKH)
		{
			if (ODKPJDPIGOE == null)
			{
				return new Vector2(ODKMBEEDKME.x, ODKMBEEDKME.y + ODKMBEEDKME.height);
			}
			Vector2 result = new Vector2(ODKMBEEDKME.x, ODKMBEEDKME.y + ODKMBEEDKME.height);
			switch (OCFDEGFMFBN)
			{
			case CKCADBKLFPD.Center:
				if (ODKPJDPIGOE.JNMGEKPDOCF != ODKMBEEDKME.height)
				{
					float num = (ODKPJDPIGOE.JNMGEKPDOCF - ODKMBEEDKME.height) * 0.5f;
					result.y += num;
				}
				break;
			case CKCADBKLFPD.Bottom:
				result.y = ODKMBEEDKME.y + ODKPJDPIGOE.JNMGEKPDOCF;
				break;
			}
			return result;
		}

		public virtual void KBAIAMOGPAG()
		{
		}

		public virtual void APGHPGJBIKC()
		{
		}

		public virtual void GCOIBHGFMOC()
		{
			NMHIDLMLBHE = null;
			ODKPJDPIGOE = null;
			MHEEICBDOEE();
		}

		public virtual void ANPDABLKCIB(ref Vector2 MKEMAJFGGCH, float MGKACLJINJA)
		{
		}

		protected abstract void MHEEICBDOEE();

		public abstract void MNCDGGGKNPH(VertexHelper IMKMEEMFBJP, Rect FHPEIBHNCNJ, Vector2 MKEMAJFGGCH, float MGKACLJINJA);

		protected DFFIIHKLOJI()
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

		public bool LELAAMKKANP(Vector2 HIBJHKBGELE)
		{
			Rect rect = new Rect(GKAHJNLDKJF);
			rect.y = rect.y + ODKPJDPIGOE.JNMGEKPDOCF - rect.height;
			return rect.Contains(HIBJHKBGELE);
		}

		public virtual void FDJONJLLDHI(PointerEventData IKDKPBFGCLO)
		{
		}
	}

	private struct GFFAPHAAAOM
	{
		[CompilerGenerated]
		private sealed class CGMILAPNKDJ
		{
			public Texture texture;

			public CGMILAPNKDJ()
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

			internal void AOPGMCIALLB(DAAJIIMIKPN d, object p)
			{
				d.AOADCNPBNJH = texture;
				if (d is OffsetDraw)
				{
					(d as OffsetDraw).FEFCMDCNIAL((Rect)p);
				}
			}
		}

		public int HGFFMDKAACO;

		public bool OJMBNIEPHOE;

		public bool JIKIEOKAGKL;

		public Rect MGLICIHLKGH;

		public List<DFFIIHKLOJI> PDDJJPFGMJO;

		public LHMINFJNPFI BKJMNPOBMGO
		{
			get
			{
				if (OJMBNIEPHOE)
				{
					if (JIKIEOKAGKL)
					{
						return LHMINFJNPFI.OffsetAndAlpha;
					}
					return LHMINFJNPFI.Alpha;
				}
				if (JIKIEOKAGKL)
				{
					return LHMINFJNPFI.Offset;
				}
				return LHMINFJNPFI.Default;
			}
		}

		public DAAJIIMIKPN GMBACJEEACH(FGANGLLJFLN AGFOOEIJDHF, Texture AOADCNPBNJH)
		{
			CGMILAPNKDJ CS_0024_003C_003E8__locals3 = new CGMILAPNKDJ();
			CS_0024_003C_003E8__locals3.texture = AOADCNPBNJH;
			long num = PDDJJPFGMJO.get_Item(0).NMHIDLMLBHE.LHJLGPFDHLL;
			num += CS_0024_003C_003E8__locals3.texture.GetInstanceID();
			return AGFOOEIJDHF.BCFIMLKEHKI(BKJMNPOBMGO, num, (DAAJIIMIKPN d, object p) =>
			{
				d.AOADCNPBNJH = CS_0024_003C_003E8__locals3.texture;
				if (d is OffsetDraw)
				{
					(d as OffsetDraw).FEFCMDCNIAL((Rect)p);
				}
			}, MGLICIHLKGH);
		}

		public bool DLIAJPJNEFK(DFFIIHKLOJI CLOBPHBLGFH)
		{
			if (HGFFMDKAACO == CLOBPHBLGFH.HGFFMDKAACO && OJMBNIEPHOE == CLOBPHBLGFH.NMHIDLMLBHE.EOIDMMMBIJJ)
			{
				if (JIKIEOKAGKL || CLOBPHBLGFH.NMHIDLMLBHE.OBMPOCGHBMN)
				{
					if (JIKIEOKAGKL == CLOBPHBLGFH.NMHIDLMLBHE.OBMPOCGHBMN)
					{
						return MGLICIHLKGH == CLOBPHBLGFH.NMHIDLMLBHE.BJCIEKDGDBB;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	private class GACJODIFIJM : DFFIIHKLOJI
	{
		public Cartoon LMFONGIMFON;

		protected override void MHEEICBDOEE()
		{
			LMFONGIMFON = null;
		}

		public override void MNCDGGGKNPH(VertexHelper IMKMEEMFBJP, Rect FHPEIBHNCNJ, Vector2 MKEMAJFGGCH, float MGKACLJINJA)
		{
			Color pBDOOFDDHFM = NMHIDLMLBHE.PBDOOFDDHFM;
			if (!(pBDOOFDDHFM.a <= 0.01f))
			{
				Vector2 HIBJHKBGELE = DKFBMMPDLDD(1f) + MKEMAJFGGCH;
				CKPHOEBPNLN.EBAIOKLLAIJ(ref HIBJHKBGELE, FHPEIBHNCNJ.height);
				(NMHIDLMLBHE.AGFOOEIJDHF.BCFIMLKEHKI(LHMINFJNPFI.Cartoon, NMHIDLMLBHE.LHJLGPFDHLL + LMFONGIMFON.GetHashCode(), (DAAJIIMIKPN GLMFLEDLPEK, object PDHMIFOADMN) =>
				{
					CartoonDraw obj = GLMFLEDLPEK as CartoonDraw;
					obj.LMFONGIMFON = LMFONGIMFON;
					obj.FGMLFAAAKPB = NMHIDLMLBHE.EOIDMMMBIJJ;
					obj.GIEAIEKBBDE = false;
				}) as CartoonDraw).LDLOOKIHCMO(HIBJHKBGELE, ODKMBEEDKME.width, ODKMBEEDKME.height, pBDOOFDDHFM);
			}
		}

		public void GGMBBFPLMHH(IIHFENCJAGM OHGNCLJIIIE, Cartoon EPCMFJADIGC, Rect JEOBKKJDPFE, NIHBKMJAKPI EPKAPFGDHLC)
		{
			NMHIDLMLBHE = OHGNCLJIIIE;
			LMFONGIMFON = EPCMFJADIGC;
			ODKMBEEDKME = JEOBKKJDPFE;
			ODKPJDPIGOE = EPKAPFGDHLC;
		}

		[CompilerGenerated]
		private void FNIENFHMMDB(DAAJIIMIKPN GLMFLEDLPEK, object PDHMIFOADMN)
		{
			CartoonDraw obj = GLMFLEDLPEK as CartoonDraw;
			obj.LMFONGIMFON = LMFONGIMFON;
			obj.FGMLFAAAKPB = NMHIDLMLBHE.EOIDMMMBIJJ;
			obj.GIEAIEKBBDE = false;
		}
	}

	private class ABCBJKLPADI : DFFIIHKLOJI
	{
		public HFMKEFCNACE IFECOKPIPNB;

		protected override void MHEEICBDOEE()
		{
			if (IFECOKPIPNB != null)
			{
				IFECOKPIPNB.EGFHCKOEIMD();
				IFECOKPIPNB = null;
			}
		}

		public void GGMBBFPLMHH(IIHFENCJAGM OHGNCLJIIIE, HFMKEFCNACE ILNNHDBMNMF, Rect JEOBKKJDPFE, NIHBKMJAKPI EPKAPFGDHLC)
		{
			if (IFECOKPIPNB != null)
			{
				IFECOKPIPNB.EGFHCKOEIMD();
			}
			NMHIDLMLBHE = OHGNCLJIIIE;
			IFECOKPIPNB = ILNNHDBMNMF;
			ODKMBEEDKME = JEOBKKJDPFE;
			ODKPJDPIGOE = EPKAPFGDHLC;
			if (IFECOKPIPNB != null)
			{
				IFECOKPIPNB.DDKJHBAGJNB();
			}
		}

		public override void MNCDGGGKNPH(VertexHelper IMKMEEMFBJP, Rect FHPEIBHNCNJ, Vector2 MKEMAJFGGCH, float MGKACLJINJA)
		{
			Color pBDOOFDDHFM = NMHIDLMLBHE.PBDOOFDDHFM;
			if (!(pBDOOFDDHFM.a <= 0.01f))
			{
				Vector4 outerUV = DataUtility.GetOuterUV(IFECOKPIPNB.GMBACJEEACH());
				Vector2 HIBJHKBGELE = DKFBMMPDLDD(1f) + MKEMAJFGGCH;
				CKPHOEBPNLN.EBAIOKLLAIJ(ref HIBJHKBGELE, FHPEIBHNCNJ.height);
				float width = ODKMBEEDKME.width;
				float height = ODKMBEEDKME.height;
				int currentVertCount = IMKMEEMFBJP.currentVertCount;
				IMKMEEMFBJP.AddVert(new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y), pBDOOFDDHFM, new Vector2(outerUV.x, outerUV.y));
				IMKMEEMFBJP.AddVert(new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y + height), pBDOOFDDHFM, new Vector2(outerUV.x, outerUV.w));
				IMKMEEMFBJP.AddVert(new Vector3(HIBJHKBGELE.x + width, HIBJHKBGELE.y + height), pBDOOFDDHFM, new Vector2(outerUV.z, outerUV.w));
				IMKMEEMFBJP.AddVert(new Vector3(HIBJHKBGELE.x + width, HIBJHKBGELE.y), pBDOOFDDHFM, new Vector2(outerUV.z, outerUV.y));
				IMKMEEMFBJP.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
				IMKMEEMFBJP.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
			}
		}
	}

	private class DPGKLFOEIBH : ABCBJKLPADI
	{
		public override void MNCDGGGKNPH(VertexHelper IMKMEEMFBJP, Rect FHPEIBHNCNJ, Vector2 MKEMAJFGGCH, float MGKACLJINJA)
		{
			if (IFECOKPIPNB == null)
			{
				return;
			}
			Color pBDOOFDDHFM = NMHIDLMLBHE.PBDOOFDDHFM;
			if (!(pBDOOFDDHFM.a <= 0.01f))
			{
				Vector2 HIBJHKBGELE = DKFBMMPDLDD(1f) + MKEMAJFGGCH;
				CKPHOEBPNLN.EBAIOKLLAIJ(ref HIBJHKBGELE, FHPEIBHNCNJ.height);
				(NMHIDLMLBHE.AGFOOEIJDHF.BCFIMLKEHKI(LHMINFJNPFI.ISprite, NMHIDLMLBHE.LHJLGPFDHLL + IFECOKPIPNB.GetHashCode(), (DAAJIIMIKPN GLMFLEDLPEK, object PDHMIFOADMN) =>
				{
					ISpriteDraw obj = GLMFLEDLPEK as ISpriteDraw;
					obj.FGMLFAAAKPB = NMHIDLMLBHE.EOIDMMMBIJJ;
					obj.GIEAIEKBBDE = false;
				}) as ISpriteDraw).LDLOOKIHCMO(IFECOKPIPNB, HIBJHKBGELE, ODKMBEEDKME.width, ODKMBEEDKME.height, pBDOOFDDHFM);
			}
		}

		[CompilerGenerated]
		private void BHCCJDDBHAC(DAAJIIMIKPN GLMFLEDLPEK, object PDHMIFOADMN)
		{
			ISpriteDraw obj = GLMFLEDLPEK as ISpriteDraw;
			obj.FGMLFAAAKPB = NMHIDLMLBHE.EOIDMMMBIJJ;
			obj.GIEAIEKBBDE = false;
		}
	}

	public class KLKJKJFDJEO : DFFIIHKLOJI
	{
		[CompilerGenerated]
		private sealed class EICNNBEINHE
		{
			public MJMJMNBGDBI node;

			public EICNNBEINHE()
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

		[CompilerGenerated]
		private sealed class ONGENBBDLNM
		{
			public Texture mainTexture;

			public EICNNBEINHE CS_0024_003C_003E8__locals1;

			public ONGENBBDLNM()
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

			internal void NICLHEEMAID(DAAJIIMIKPN d, object p)
			{
				OutlineDraw obj = d as OutlineDraw;
				obj.FGMLFAAAKPB = CS_0024_003C_003E8__locals1.node.EOIDMMMBIJJ;
				obj.AOADCNPBNJH = mainTexture;
			}
		}

		[CompilerGenerated]
		private sealed class JPIGKLJJAHG
		{
			public Texture mainTexture;

			public EICNNBEINHE CS_0024_003C_003E8__locals2;

			public JPIGKLJJAHG()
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

			internal void DDJPOIGCFGB(DAAJIIMIKPN d, object p)
			{
				OutlineDraw obj = d as OutlineDraw;
				obj.FGMLFAAAKPB = CS_0024_003C_003E8__locals2.node.EOIDMMMBIJJ;
				obj.AOADCNPBNJH = mainTexture;
			}
		}

		public string EFAOABPGIJN;

		private const float GDECEFIFBPC = 2f;

		private static CharacterInfo MDEDKNDDDHB;

		private static float GJGENEJIPMF;

		private static float PKINHFGFJJD;

		private static float PBDKHEMOJEE;

		private static float LOCJMOCHEKB;

		private static Vector3 BOBAPENJGNL;

		public override bool EKGOKKIKPIJ => true;

		public MJMJMNBGDBI FLECDLKDAFF
		{
			get
			{
				return (MJMJMNBGDBI)NMHIDLMLBHE;
			}
			set
			{
				NMHIDLMLBHE = value;
			}
		}

		public override void APGHPGJBIKC()
		{
			NMHIDLMLBHE?.APMPKCCHNPN();
		}

		public override void MNCDGGGKNPH(VertexHelper IMKMEEMFBJP, Rect FHPEIBHNCNJ, Vector2 MKEMAJFGGCH, float MGKACLJINJA)
		{
			EICNNBEINHE eICNNBEINHE = new EICNNBEINHE();
			eICNNBEINHE.node = FLECDLKDAFF;
			Color color = eICNNBEINHE.node.ILNDAJOHOEM;
			if (color.a <= 0.01f)
			{
				return;
			}
			int currentIndexCount = IMKMEEMFBJP.currentIndexCount;
			float num = 1f / MGKACLJINJA;
			Vector2 HIBJHKBGELE = DKFBMMPDLDD(num) + MKEMAJFGGCH;
			CKPHOEBPNLN.EBAIOKLLAIJ(ref HIBJHKBGELE, FHPEIBHNCNJ.height);
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			Font lKNGCMLKGGK = eICNNBEINHE.node.LKNGCMLKGGK;
			float num4 = eICNNBEINHE.node.AGFOOEIJDHF.NNFLBGMNAPL(lKNGCMLKGGK);
			FontStyle gJONMDEENPA = eICNNBEINHE.node.GJONMDEENPA;
			int size = (int)((float)eICNNBEINHE.node.ANGHCGIPIMM * MGKACLJINJA);
			lKNGCMLKGGK.RequestCharactersInTexture(EFAOABPGIJN, size, gJONMDEENPA);
			Vector2 zero = Vector2.zero;
			for (int i = 0; i < EFAOABPGIJN.Length; i++)
			{
				if (lKNGCMLKGGK.GetCharacterInfo(EFAOABPGIJN.get_Chars(i), out MDEDKNDDDHB, size, gJONMDEENPA))
				{
					int currentVertCount = IMKMEEMFBJP.currentVertCount;
					GJGENEJIPMF = HIBJHKBGELE.x + (zero.x + (float)MDEDKNDDDHB.minX) * num;
					PKINHFGFJJD = HIBJHKBGELE.y + (zero.y + (float)MDEDKNDDDHB.minY) * num;
					PBDKHEMOJEE = HIBJHKBGELE.x + (zero.x + (float)MDEDKNDDDHB.maxX) * num;
					LOCJMOCHEKB = HIBJHKBGELE.y + (zero.y + (float)MDEDKNDDDHB.maxY) * num;
					BOBAPENJGNL.x = GJGENEJIPMF;
					BOBAPENJGNL.y = LOCJMOCHEKB;
					IMKMEEMFBJP.AddVert(BOBAPENJGNL, color, MDEDKNDDDHB.uvTopLeft);
					BOBAPENJGNL.x = PBDKHEMOJEE;
					BOBAPENJGNL.y = LOCJMOCHEKB;
					IMKMEEMFBJP.AddVert(BOBAPENJGNL, color, MDEDKNDDDHB.uvTopRight);
					BOBAPENJGNL.x = PBDKHEMOJEE;
					BOBAPENJGNL.y = PKINHFGFJJD;
					IMKMEEMFBJP.AddVert(BOBAPENJGNL, color, MDEDKNDDDHB.uvBottomRight);
					BOBAPENJGNL.x = GJGENEJIPMF;
					BOBAPENJGNL.y = PKINHFGFJJD;
					IMKMEEMFBJP.AddVert(BOBAPENJGNL, color, MDEDKNDDDHB.uvBottomLeft);
					IMKMEEMFBJP.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
					IMKMEEMFBJP.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
					zero.x += (float)MDEDKNDDDHB.advance + num4;
					num2 = Mathf.Min(PKINHFGFJJD, num2);
					num3 = Mathf.Max(LOCJMOCHEKB, num3);
				}
			}
			bool flag = false;
			if (eICNNBEINHE.node.EOOFFGOAHHH || eICNNBEINHE.node.GILFNMBEINC)
			{
				flag = true;
				eICNNBEINHE.node.LDNKIJLFIKG(out MDEDKNDDDHB);
				Vector2 vector = new Vector2(HIBJHKBGELE.x, HIBJHKBGELE.y - 2f);
				if (eICNNBEINHE.node.EOOFFGOAHHH)
				{
					ONGENBBDLNM CS_0024_003C_003E8__locals19 = new ONGENBBDLNM();
					CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1 = eICNNBEINHE;
					CS_0024_003C_003E8__locals19.mainTexture = CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.node.LKNGCMLKGGK.material.mainTexture;
					(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.node.AGFOOEIJDHF.BCFIMLKEHKI(LHMINFJNPFI.Outline, CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.node.LHJLGPFDHLL + CS_0024_003C_003E8__locals19.mainTexture.GetInstanceID(), (DAAJIIMIKPN d, object p) =>
					{
						OutlineDraw obj = d as OutlineDraw;
						obj.FGMLFAAAKPB = CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.node.EOIDMMMBIJJ;
						obj.AOADCNPBNJH = CS_0024_003C_003E8__locals19.mainTexture;
					}) as OutlineDraw).CPAPCLOMCNF(CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.node, vector, ODKMBEEDKME.width, 2f * num, color, MDEDKNDDDHB.uv.center, CS_0024_003C_003E8__locals19.CS_0024_003C_003E8__locals1.node.DAOLHMMLBOC);
				}
				else
				{
					CKPHOEBPNLN.CPAPCLOMCNF(IMKMEEMFBJP, vector, MDEDKNDDDHB.uv.center, ODKMBEEDKME.width, 2f * num, color);
				}
			}
			if (eICNNBEINHE.node.KGKJPGLBMDA || eICNNBEINHE.node.BJFOIBMBLFL)
			{
				if (!flag)
				{
					flag = true;
					eICNNBEINHE.node.LDNKIJLFIKG(out MDEDKNDDDHB);
				}
				Vector2 vector2 = new Vector2(HIBJHKBGELE.x, (num3 + num2) * 0.5f + 1f * num);
				if (eICNNBEINHE.node.KGKJPGLBMDA)
				{
					JPIGKLJJAHG CS_0024_003C_003E8__locals21 = new JPIGKLJJAHG();
					CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2 = eICNNBEINHE;
					CS_0024_003C_003E8__locals21.mainTexture = CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.node.LKNGCMLKGGK.material.mainTexture;
					(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.node.AGFOOEIJDHF.BCFIMLKEHKI(LHMINFJNPFI.Outline, CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.node.LHJLGPFDHLL + CS_0024_003C_003E8__locals21.mainTexture.GetInstanceID(), (DAAJIIMIKPN d, object p) =>
					{
						OutlineDraw obj = d as OutlineDraw;
						obj.FGMLFAAAKPB = CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.node.EOIDMMMBIJJ;
						obj.AOADCNPBNJH = CS_0024_003C_003E8__locals21.mainTexture;
					}) as OutlineDraw).CPAPCLOMCNF(CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.node, vector2, ODKMBEEDKME.width, 2f * num, color, MDEDKNDDDHB.uv.center, CS_0024_003C_003E8__locals21.CS_0024_003C_003E8__locals2.node.DAOLHMMLBOC);
				}
				else
				{
					CKPHOEBPNLN.CPAPCLOMCNF(IMKMEEMFBJP, vector2, MDEDKNDDDHB.uv.center, ODKMBEEDKME.width, 2f * num, color);
				}
			}
			switch (eICNNBEINHE.node.OMDPMFDBGBO)
			{
			case CLGGIBJLNAJ.Outline:
				JAMGMAMHGEE.CDMJDHGJKLE(IMKMEEMFBJP, currentIndexCount, eICNNBEINHE.node.HCCFOHFCGHI, eICNNBEINHE.node.KOGNPAGPIFG);
				break;
			case CLGGIBJLNAJ.Shadow:
				JAMGMAMHGEE.MFFBFJGEHEB(IMKMEEMFBJP, currentIndexCount, eICNNBEINHE.node.HCCFOHFCGHI, eICNNBEINHE.node.KOGNPAGPIFG);
				break;
			}
		}

		private static TextAnchor ALIFIOIHLHO(TextAnchor BFJLIJLCNDM)
		{
			switch (BFJLIJLCNDM)
			{
			case TextAnchor.UpperLeft:
			case TextAnchor.UpperCenter:
			case TextAnchor.UpperRight:
				return TextAnchor.UpperLeft;
			case TextAnchor.MiddleLeft:
			case TextAnchor.MiddleCenter:
			case TextAnchor.MiddleRight:
				return TextAnchor.MiddleCenter;
			case TextAnchor.LowerLeft:
			case TextAnchor.LowerCenter:
			case TextAnchor.LowerRight:
				return TextAnchor.LowerLeft;
			default:
				return TextAnchor.MiddleCenter;
			}
		}

		protected override void MHEEICBDOEE()
		{
			EFAOABPGIJN = null;
		}

		public override void KBAIAMOGPAG()
		{
			NMHIDLMLBHE.PPILHJNHNNK();
		}

		public override void GHGEBEFDNCB(float MGKACLJINJA)
		{
			if (ODKPJDPIGOE == null)
			{
				return;
			}
			MJMJMNBGDBI mJMJMNBGDBI = FLECDLKDAFF;
			Font lKNGCMLKGGK = mJMJMNBGDBI.LKNGCMLKGGK;
			FontStyle gJONMDEENPA = mJMJMNBGDBI.GJONMDEENPA;
			int size = (int)((float)mJMJMNBGDBI.ANGHCGIPIMM * MGKACLJINJA);
			lKNGCMLKGGK.RequestCharactersInTexture(EFAOABPGIJN, size, gJONMDEENPA);
			for (int i = 0; i < EFAOABPGIJN.Length; i++)
			{
				if (lKNGCMLKGGK.GetCharacterInfo(EFAOABPGIJN.get_Chars(i), out MDEDKNDDDHB, size, gJONMDEENPA))
				{
					ODKPJDPIGOE.GBOCHNIMIFF = Mathf.Min(MDEDKNDDDHB.minY, ODKPJDPIGOE.GBOCHNIMIFF);
					ODKPJDPIGOE.KNANNLAAHBJ = Mathf.Max(MDEDKNDDDHB.maxY, ODKPJDPIGOE.KNANNLAAHBJ);
				}
			}
		}

		public override Vector2 DKFBMMPDLDD(float BNGLJAPHDKH)
		{
			Vector2 result = new Vector2(ODKMBEEDKME.x, ODKMBEEDKME.y + ODKMBEEDKME.height);
			switch (OCFDEGFMFBN)
			{
			case CKCADBKLFPD.Top:
				result.y = ODKMBEEDKME.y + ODKPJDPIGOE.KNANNLAAHBJ * BNGLJAPHDKH;
				break;
			case CKCADBKLFPD.Center:
				result.y = ODKMBEEDKME.y + ODKPJDPIGOE.KNANNLAAHBJ * BNGLJAPHDKH;
				result.y += (ODKPJDPIGOE.JNMGEKPDOCF - (ODKPJDPIGOE.KNANNLAAHBJ - ODKPJDPIGOE.GBOCHNIMIFF) * BNGLJAPHDKH) * 0.5f;
				break;
			case CKCADBKLFPD.Bottom:
				result.y = ODKMBEEDKME.y + ODKPJDPIGOE.JNMGEKPDOCF + ODKPJDPIGOE.GBOCHNIMIFF * BNGLJAPHDKH;
				break;
			}
			return result;
		}

		public void GGMBBFPLMHH(MJMJMNBGDBI OHGNCLJIIIE, string GIANBBJADPH, Rect JEOBKKJDPFE, NIHBKMJAKPI EPKAPFGDHLC)
		{
			NMHIDLMLBHE = OHGNCLJIIIE;
			EFAOABPGIJN = GIANBBJADPH;
			ODKMBEEDKME = JEOBKKJDPFE;
			ODKPJDPIGOE = EPKAPFGDHLC;
		}

		public override void ANPDABLKCIB(ref Vector2 MKEMAJFGGCH, float MGKACLJINJA)
		{
			if (ODKPJDPIGOE == null)
			{
				return;
			}
			MJMJMNBGDBI mJMJMNBGDBI = FLECDLKDAFF;
			Font lKNGCMLKGGK = mJMJMNBGDBI.LKNGCMLKGGK;
			FontStyle gJONMDEENPA = mJMJMNBGDBI.GJONMDEENPA;
			int size = (int)((float)mJMJMNBGDBI.ANGHCGIPIMM * MGKACLJINJA);
			lKNGCMLKGGK.RequestCharactersInTexture(EFAOABPGIJN, size, gJONMDEENPA);
			if (ODKMBEEDKME.x == 0f && lKNGCMLKGGK.GetCharacterInfo(EFAOABPGIJN.get_Chars(0), out MDEDKNDDDHB, size, gJONMDEENPA))
			{
				MKEMAJFGGCH.x = MDEDKNDDDHB.minX;
			}
			float num = float.MinValue;
			for (int i = 0; i < EFAOABPGIJN.Length; i++)
			{
				if (lKNGCMLKGGK.GetCharacterInfo(EFAOABPGIJN.get_Chars(i), out MDEDKNDDDHB, size, gJONMDEENPA))
				{
					num = Mathf.Max(MDEDKNDDDHB.maxY, MKEMAJFGGCH.y);
				}
			}
			MKEMAJFGGCH.y = Mathf.Max(MKEMAJFGGCH.y, ODKPJDPIGOE.JNMGEKPDOCF - num);
		}
	}

	[CompilerGenerated]
	private sealed class FBOGENIDMML
	{
		public DFFIIHKLOJI bd;

		public FBOGENIDMML()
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

		internal bool NICLHEEMAID(GFFAPHAAAOM k)
		{
			return k.DLIAJPJNEFK(bd);
		}
	}

	private FGANGLLJFLN HAJKJNDDNEG;

	private List<DFFIIHKLOJI> EPJIGFKIIOD = new List<DFFIIHKLOJI>();

	[CompilerGenerated]
	private List<Texture> FIDHNICAGAM__BackingField;

	private static List<GFFAPHAAAOM> IBOBFBGOPEF = new List<GFFAPHAAAOM>();

	private Vector2 NIGPEDPFPGJ;

	public List<DFFIIHKLOJI> DNKHHNJPBIO => EPJIGFKIIOD;

	public List<Texture> BENLCAGKOJI
	{
		[CompilerGenerated]
		get
		{
			return FIDHNICAGAM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FIDHNICAGAM__BackingField = value;
		}
	}

	public bool JCKLKPMBLED => EPJIGFKIIOD.Count == 0;

	public void HBBELCOIJFF(NIHBKMJAKPI EPKAPFGDHLC, MJMJMNBGDBI OHGNCLJIIIE, string EFAOABPGIJN, Rect ODKMBEEDKME)
	{
		KLKJKJFDJEO kLKJKJFDJEO = global::JCEKMGPHHEN<KLKJKJFDJEO>.GMBACJEEACH();
		kLKJKJFDJEO.GGMBBFPLMHH(OHGNCLJIIIE, EFAOABPGIJN, ODKMBEEDKME, EPKAPFGDHLC);
		EPJIGFKIIOD.Add(kLKJKJFDJEO);
		kLKJKJFDJEO.HGFFMDKAACO = BENLCAGKOJI.IndexOf(OHGNCLJIIIE.LKNGCMLKGGK.material.mainTexture);
		if (kLKJKJFDJEO.HGFFMDKAACO == -1)
		{
			kLKJKJFDJEO.HGFFMDKAACO = BENLCAGKOJI.Count;
			BENLCAGKOJI.Add(OHGNCLJIIIE.LKNGCMLKGGK.material.mainTexture);
		}
	}

	public DFFIIHKLOJI GMBACJEEACH(Vector2 HIBJHKBGELE)
	{
		DFFIIHKLOJI dFFIIHKLOJI = null;
		HIBJHKBGELE -= NIGPEDPFPGJ;
		for (int i = 0; i < EPJIGFKIIOD.Count; i++)
		{
			dFFIIHKLOJI = EPJIGFKIIOD.get_Item(i);
			if (dFFIIHKLOJI.LELAAMKKANP(HIBJHKBGELE))
			{
				return dFFIIHKLOJI;
			}
		}
		return null;
	}

	public void MNCDGGGKNPH(VertexHelper IMKMEEMFBJP, Rect ODKMBEEDKME, Vector2 MKEMAJFGGCH, float MGKACLJINJA, Mesh MALABJEAKIP, Material AJKENNFBOGF)
	{
		NIGPEDPFPGJ = MKEMAJFGGCH;
		IBOBFBGOPEF.Clear();
		for (int i = 0; i < EPJIGFKIIOD.Count; i++)
		{
			FBOGENIDMML CS_0024_003C_003E8__locals8 = new FBOGENIDMML();
			CS_0024_003C_003E8__locals8.bd = EPJIGFKIIOD.get_Item(i);
			int num = IBOBFBGOPEF.FindIndex((GFFAPHAAAOM k) => k.DLIAJPJNEFK(CS_0024_003C_003E8__locals8.bd));
			if (num == -1)
			{
				GFFAPHAAAOM item = new GFFAPHAAAOM
				{
					HGFFMDKAACO = CS_0024_003C_003E8__locals8.bd.HGFFMDKAACO,
					JIKIEOKAGKL = CS_0024_003C_003E8__locals8.bd.NMHIDLMLBHE.OBMPOCGHBMN,
					OJMBNIEPHOE = CS_0024_003C_003E8__locals8.bd.NMHIDLMLBHE.EOIDMMMBIJJ,
					MGLICIHLKGH = CS_0024_003C_003E8__locals8.bd.NMHIDLMLBHE.BJCIEKDGDBB,
					PDDJJPFGMJO = global::HEBADPJFAAP<DFFIIHKLOJI>.GMBACJEEACH()
				};
				IBOBFBGOPEF.Add(item);
				item.PDDJJPFGMJO.Add(CS_0024_003C_003E8__locals8.bd);
			}
			else
			{
				IBOBFBGOPEF.get_Item(num).PDDJJPFGMJO.Add(CS_0024_003C_003E8__locals8.bd);
			}
		}
		IMKMEEMFBJP.Clear();
		for (int num2 = 0; num2 < IBOBFBGOPEF.Count; num2++)
		{
			GFFAPHAAAOM gFFAPHAAAOM = IBOBFBGOPEF.get_Item(num2);
			for (int num3 = 0; num3 < gFFAPHAAAOM.PDDJJPFGMJO.Count; num3++)
			{
				gFFAPHAAAOM.PDDJJPFGMJO.get_Item(num3).MNCDGGGKNPH(IMKMEEMFBJP, ODKMBEEDKME, MKEMAJFGGCH, MGKACLJINJA);
			}
			if (IMKMEEMFBJP.currentVertCount != 0)
			{
				DAAJIIMIKPN dAAJIIMIKPN = gFFAPHAAAOM.GMBACJEEACH(HAJKJNDDNEG, BENLCAGKOJI.get_Item(gFFAPHAAAOM.HGFFMDKAACO));
				IMKMEEMFBJP.FillMesh(MALABJEAKIP);
				dAAJIIMIKPN.FMDELILNLAE(MALABJEAKIP);
				IMKMEEMFBJP.Clear();
			}
			global::HEBADPJFAAP<DFFIIHKLOJI>.GCOIBHGFMOC(gFFAPHAAAOM.PDDJJPFGMJO);
		}
		IBOBFBGOPEF.Clear();
	}

	public void NFDIALHDKIK(float MGKACLJINJA)
	{
		for (int i = 0; i < EPJIGFKIIOD.Count; i++)
		{
			EPJIGFKIIOD.get_Item(i).GHGEBEFDNCB(MGKACLJINJA);
		}
	}

	public void MAKPCMNIJIN(NIHBKMJAKPI EPKAPFGDHLC, IIHFENCJAGM OHGNCLJIIIE, Cartoon LMFONGIMFON, Rect ODKMBEEDKME)
	{
		if (LMFONGIMFON != null)
		{
			GACJODIFIJM gACJODIFIJM = global::JCEKMGPHHEN<GACJODIFIJM>.GMBACJEEACH();
			gACJODIFIJM.GGMBBFPLMHH(OHGNCLJIIIE, LMFONGIMFON, ODKMBEEDKME, EPKAPFGDHLC);
			EPJIGFKIIOD.Add(gACJODIFIJM);
		}
	}

	public void FKDNDABONGI(NIHBKMJAKPI EPKAPFGDHLC, IIHFENCJAGM OHGNCLJIIIE, HFMKEFCNACE IFECOKPIPNB, Rect ODKMBEEDKME)
	{
		if (IFECOKPIPNB != null)
		{
			Sprite sprite = IFECOKPIPNB.GMBACJEEACH();
			ABCBJKLPADI aBCBJKLPADI = global::JCEKMGPHHEN<ABCBJKLPADI>.GMBACJEEACH();
			aBCBJKLPADI.GGMBBFPLMHH(OHGNCLJIIIE, IFECOKPIPNB, ODKMBEEDKME, EPKAPFGDHLC);
			EPJIGFKIIOD.Add(aBCBJKLPADI);
			aBCBJKLPADI.HGFFMDKAACO = BENLCAGKOJI.IndexOf(sprite.texture);
			if (aBCBJKLPADI.HGFFMDKAACO == -1)
			{
				aBCBJKLPADI.HGFFMDKAACO = BENLCAGKOJI.Count;
				BENLCAGKOJI.Add(sprite.texture);
			}
		}
	}

	public void JGHDFFCFJMF(NIHBKMJAKPI EPKAPFGDHLC, IIHFENCJAGM OHGNCLJIIIE, HFMKEFCNACE IFECOKPIPNB, Rect ODKMBEEDKME)
	{
		if (IFECOKPIPNB.GMBACJEEACH() != null)
		{
			FKDNDABONGI(EPKAPFGDHLC, OHGNCLJIIIE, IFECOKPIPNB, ODKMBEEDKME);
			return;
		}
		DPGKLFOEIBH dPGKLFOEIBH = global::JCEKMGPHHEN<DPGKLFOEIBH>.GMBACJEEACH();
		dPGKLFOEIBH.GGMBBFPLMHH(OHGNCLJIIIE, IFECOKPIPNB, ODKMBEEDKME, EPKAPFGDHLC);
		EPJIGFKIIOD.Add(dPGKLFOEIBH);
	}

	public void GMBACJEEACH(List<DFFIIHKLOJI> NECKMGPFDDP, IIHFENCJAGM AFDHMAGKNFB)
	{
		DFFIIHKLOJI dFFIIHKLOJI = null;
		for (int i = 0; i < EPJIGFKIIOD.Count; i++)
		{
			dFFIIHKLOJI = EPJIGFKIIOD.get_Item(i);
			if (dFFIIHKLOJI.NMHIDLMLBHE == AFDHMAGKNFB)
			{
				NECKMGPFDDP.Add(dFFIIHKLOJI);
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		BENLCAGKOJI.Clear();
		DFFIIHKLOJI dFFIIHKLOJI = null;
		for (int i = 0; i < EPJIGFKIIOD.Count; i++)
		{
			dFFIIHKLOJI = EPJIGFKIIOD.get_Item(i);
			dFFIIHKLOJI.GCOIBHGFMOC();
			if (dFFIIHKLOJI is KLKJKJFDJEO)
			{
				global::JCEKMGPHHEN<KLKJKJFDJEO>.GBCNPCHKCBF((KLKJKJFDJEO)dFFIIHKLOJI);
			}
			else if (dFFIIHKLOJI is ABCBJKLPADI)
			{
				global::JCEKMGPHHEN<ABCBJKLPADI>.GBCNPCHKCBF((ABCBJKLPADI)dFFIIHKLOJI);
			}
			else if (dFFIIHKLOJI is DPGKLFOEIBH)
			{
				global::JCEKMGPHHEN<DPGKLFOEIBH>.GBCNPCHKCBF((DPGKLFOEIBH)dFFIIHKLOJI);
			}
		}
		EPJIGFKIIOD.Clear();
	}

	public void ANPDABLKCIB(ref Vector2 MKEMAJFGGCH, float MGKACLJINJA, float CAJHIBBMENF)
	{
		for (int i = 0; i < EPJIGFKIIOD.Count; i++)
		{
			if (!(EPJIGFKIIOD.get_Item(i).ODKMBEEDKME.y > CAJHIBBMENF))
			{
				if (!EPJIGFKIIOD.get_Item(i).EKGOKKIKPIJ)
				{
					MKEMAJFGGCH = Vector2.zero;
					break;
				}
				EPJIGFKIIOD.get_Item(i).ANPDABLKCIB(ref MKEMAJFGGCH, MGKACLJINJA);
			}
		}
	}

	public DFFIGFFNPIC(FGANGLLJFLN GPOELMKMMCB)
	{
		HAJKJNDDNEG = GPOELMKMMCB;
		BENLCAGKOJI = new List<Texture>();
	}
}
