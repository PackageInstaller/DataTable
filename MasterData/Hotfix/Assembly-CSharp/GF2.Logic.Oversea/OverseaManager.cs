using CommonFrameWork;

namespace GF2.Logic.Oversea;

public class OverseaManager : Singleton<OverseaManager>
{
	public class StoreInfoOversea
	{
		public string displayPrice = "";

		public string displayPriceWoSymbol = "";

		public string productIdentifier = "";

		public uint storeId;

		public bool isDiscount;

		public uint gf_price;

		public string gf_symbol;

		public string price = "";

		public string currencyCode = "";

		public string razerPackageCode = "";

		public string razerPackageName = "";
	}

	private PAGPEAKEIPA MBLPOKKNGMC;

	public StoreInfoOversea KPMMHGAODOD(uint KMAEHLLIODO, bool POGDFJJMMEA)
	{
		return MBLPOKKNGMC.HPAGLNPNMMP(KMAEHLLIODO, POGDFJJMMEA);
	}

	public bool IBMHHFADMAC()
	{
		return KBEBLHEANKM.LHPJEEKKJCE();
	}

	public bool LMBKDOPMMJF()
	{
		if (KBEBLHEANKM.BMFEIGNDHHH() && KBEBLHEANKM.JMCMDBIOGOP())
		{
			if (MBLPOKKNGMC != null)
			{
				return MBLPOKKNGMC.FDMHALCOKAC();
			}
			return false;
		}
		return true;
	}

	protected override void AJDJGIBPJBJ()
	{
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			MBLPOKKNGMC = new JMMFDLCKMIL();
			return;
		}
		if (KBEBLHEANKM.BMFEIGNDHHH())
		{
			if (KBEBLHEANKM.OKNPILEHHAG())
			{
				MBLPOKKNGMC = new OICAGLIAKIJ();
			}
			else if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				MBLPOKKNGMC = new AFGOEKJJPGI();
			}
		}
		if (MBLPOKKNGMC == null)
		{
			MBLPOKKNGMC = new KHLMNINPBNL();
		}
	}

	public void GFIGAHFPJON()
	{
		MBLPOKKNGMC.DPOANNKIAAH();
	}

	public void POGAHCAHHCC(string[] BLBAOLKJKLI)
	{
		MBLPOKKNGMC.KFGEEMDMHCO(BLBAOLKJKLI);
	}
}
