using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CMBMNGLPFIJ
{
	private List<JFLHEADMGFH> PHGPKDJJHEC = new List<JFLHEADMGFH>();

	[CompilerGenerated]
	private readonly List<MPCAEBJJGFD> ACOOODCKBCJ__BackingField = new List<MPCAEBJJGFD>();

	[CompilerGenerated]
	private readonly List<MPCAEBJJGFD> GBHAEMLJIIA__BackingField = new List<MPCAEBJJGFD>();

	public List<MPCAEBJJGFD> GBOPJBGGPHK
	{
		[CompilerGenerated]
		get
		{
			return ACOOODCKBCJ__BackingField;
		}
	}

	public List<MPCAEBJJGFD> MEBIPEPJHAP
	{
		[CompilerGenerated]
		get
		{
			return GBHAEMLJIIA__BackingField;
		}
	}

	public void ANPEEFAMHHC()
	{
		PHGPKDJJHEC.Sort((JFLHEADMGFH l, JFLHEADMGFH r) => l.EAMIIIMDADH.CompareTo(r.EAMIIIMDADH));
	}

	public void NIJCKENBIHJ()
	{
		PHGPKDJJHEC.Clear();
		GBOPJBGGPHK.Clear();
		MEBIPEPJHAP.Clear();
	}

	public int NALGFLPCHHK()
	{
		return PHGPKDJJHEC.Count;
	}

	public void JEAMBFOIOEA(uint EAMIIIMDADH, uint LMMPEMFIIEI, uint AHNPJPCHCPF)
	{
		JFLHEADMGFH item = new JFLHEADMGFH
		{
			EAMIIIMDADH = EAMIIIMDADH,
			LMMPEMFIIEI = LMMPEMFIIEI,
			AHNPJPCHCPF = AHNPJPCHCPF
		};
		PHGPKDJJHEC.Add(item);
	}

	public JFLHEADMGFH GHHOCGCDFAB(int JFDBEBMJNEE)
	{
		return PHGPKDJJHEC.get_Item(JFDBEBMJNEE);
	}

	public void FOACNOAIBME(uint KOKKEMABOMA, uint INBEPFFJIJG)
	{
		GBOPJBGGPHK.Add(new MPCAEBJJGFD
		{
			IMJMMNPMIEH = (int)KOKKEMABOMA,
			INBEPFFJIJG = (int)INBEPFFJIJG
		});
	}

	public void AJHEFNKNBPO(uint KOKKEMABOMA, uint INBEPFFJIJG)
	{
		MEBIPEPJHAP.Add(new MPCAEBJJGFD
		{
			IMJMMNPMIEH = (int)KOKKEMABOMA,
			INBEPFFJIJG = (int)INBEPFFJIJG
		});
	}
}
