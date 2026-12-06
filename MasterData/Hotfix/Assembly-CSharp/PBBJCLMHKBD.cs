using XLua.LuaUiBind;

public class PBBJCLMHKBD : JJJIPEBLKII
{
	public LuaBindingNew LHPPHCKAHNK;

	public ScrollListChild DDDIJFJKCDL;

	public ScrollListChild KOFMAHKELIG;

	public ScrollListChild LIAAEFNCOAM;

	public ScrollListChild KEDEPEBOHPJ;

	public ScrollListChild GDDOHBIPDLI;

	public ScrollListChild IEEJNBGNEBM;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mComp_Quest", out LHPPHCKAHNK);
		if (LHPPHCKAHNK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("找不到mComp_Quest的绑定");
			return;
		}
		LHPPHCKAHNK.DEEGNNPPAOH<ScrollListChild>("mList_Explore", out DDDIJFJKCDL);
		LHPPHCKAHNK.DEEGNNPPAOH<ScrollListChild>("mList_Ethnic", out KOFMAHKELIG);
		LHPPHCKAHNK.DEEGNNPPAOH<ScrollListChild>("mList_Step", out LIAAEFNCOAM);
		LHPPHCKAHNK.DEEGNNPPAOH<ScrollListChild>("mList_Extra1", out KEDEPEBOHPJ);
		LHPPHCKAHNK.DEEGNNPPAOH<ScrollListChild>("mList_Extra2", out GDDOHBIPDLI);
		LHPPHCKAHNK.DEEGNNPPAOH<ScrollListChild>("mList_Carrier", out IEEJNBGNEBM);
	}

	public void GCOIBHGFMOC()
	{
		DDDIJFJKCDL?.PNIJEOPHBEE();
		KOFMAHKELIG?.PNIJEOPHBEE();
		LIAAEFNCOAM?.PNIJEOPHBEE();
		KEDEPEBOHPJ?.PNIJEOPHBEE();
		GDDOHBIPDLI?.PNIJEOPHBEE();
	}
}
