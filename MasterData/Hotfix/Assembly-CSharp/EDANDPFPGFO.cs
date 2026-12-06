using System.Collections.Generic;

public static class EDANDPFPGFO<T> where T : IIHFENCJAGM, new()
{
	public interface EBHKFFNOHNI
	{
		T GMBACJEEACH();

		void GCOIBHGFMOC();

		void GBCNPCHKCBF(T IMBDBDFDNLH);
	}

	private class LOBICONHGJC : EBHKFFNOHNI
	{
		private void MCNMFBADAAM(T IMBDBDFDNLH)
		{
		}

		void EBHKFFNOHNI.GBCNPCHKCBF(T IMBDBDFDNLH)
		{
			//ILSpy generated this explicit interface implementation from .override directive in MCNMFBADAAM
			this.MCNMFBADAAM(IMBDBDFDNLH);
		}

		private T IFHMDJOECGD()
		{
			_ = 3;
			/*Error near IL_0001: Invalid field token*/;
		}

		T EBHKFFNOHNI.GMBACJEEACH()
		{
			//ILSpy generated this explicit interface implementation from .override directive in IFHMDJOECGD
			return this.IFHMDJOECGD();
		}

		public LOBICONHGJC()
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

		private void NNIAIBCNEKL()
		{
		}

		void EBHKFFNOHNI.GCOIBHGFMOC()
		{
			//ILSpy generated this explicit interface implementation from .override directive in NNIAIBCNEKL
			this.NNIAIBCNEKL();
		}
	}

	private class HOIPMHGFGHJ : EBHKFFNOHNI
	{
		private Queue<T> HGMDDOOFKFH;

		private T IFHMDJOECGD()
		{
			if (HGMDDOOFKFH.Count == 0)
			{
				return new T();
			}
			return HGMDDOOFKFH.Dequeue();
		}

		T EBHKFFNOHNI.GMBACJEEACH()
		{
			//ILSpy generated this explicit interface implementation from .override directive in IFHMDJOECGD
			return this.IFHMDJOECGD();
		}

		private void MCNMFBADAAM(T IMBDBDFDNLH)
		{
			HGMDDOOFKFH.Enqueue(IMBDBDFDNLH);
		}

		void EBHKFFNOHNI.GBCNPCHKCBF(T IMBDBDFDNLH)
		{
			//ILSpy generated this explicit interface implementation from .override directive in MCNMFBADAAM
			this.MCNMFBADAAM(IMBDBDFDNLH);
		}

		public HOIPMHGFGHJ(int INBEPFFJIJG)
		{
			HGMDDOOFKFH = new Queue<T>(INBEPFFJIJG);
			for (int i = 0; i < INBEPFFJIJG; i++)
			{
				HGMDDOOFKFH.Enqueue(new T());
			}
		}

		private void NNIAIBCNEKL()
		{
			HGMDDOOFKFH.Clear();
		}

		void EBHKFFNOHNI.GCOIBHGFMOC()
		{
			//ILSpy generated this explicit interface implementation from .override directive in NNIAIBCNEKL
			this.NNIAIBCNEKL();
		}
	}

	private static EBHKFFNOHNI JEKBCECGHJP;

	public static void GGMBBFPLMHH(int INBEPFFJIJG)
	{
		if (JEKBCECGHJP == null)
		{
			JEKBCECGHJP = new HOIPMHGFGHJ(INBEPFFJIJG);
		}
	}

	public static void NEIFACNKICH()
	{
		JEKBCECGHJP = new LOBICONHGJC();
	}

	public static T GMBACJEEACH()
	{
		if (JEKBCECGHJP == null)
		{
			JEKBCECGHJP = new HOIPMHGFGHJ(8);
		}
		return JEKBCECGHJP.GMBACJEEACH();
	}

	public static void GBCNPCHKCBF(T GIANBBJADPH)
	{
		JEKBCECGHJP.GBCNPCHKCBF(GIANBBJADPH);
	}

	public static void GCOIBHGFMOC()
	{
		if (JEKBCECGHJP != null)
		{
			JEKBCECGHJP.GCOIBHGFMOC();
		}
	}
}
