using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class JOHPPPCJJGA
{
	private int AGABAINNCEO;

	private uint FEPFKAGJCAB;

	private RaycastHit[] BLPLCHDGCKA = new RaycastHit[1];

	private Camera KPADMDOFCMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public void ACKHELIEMDB(int IIABNEPOPIF)
	{
		if (IIABNEPOPIF != -1)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.FLGKOIJPAOH(IIABNEPOPIF);
		}
	}

	public void EOGHFFGOFGL(Vector3 GPAMMKPMLML, uint PJMBHGEABBN, int GELGOBKOBBK = -1)
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.CGHHBJJFPDF(AGABAINNCEO, FEPFKAGJCAB);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.JDPNFJIFNHE(PJMBHGEABBN);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NDNOLLAODDM(HAGLNLAFGNA: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnStaffChanged, null, null);
	}

	public void AIJNCAPLLCJ()
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NDNOLLAODDM(HAGLNLAFGNA: false);
		if (AGABAINNCEO >= 0)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NKEGLMEHJNH(FEPFKAGJCAB, AGABAINNCEO, JMIBAFKJDJF: true);
		}
	}

	public bool LPKLMNDLCLL(Vector3 GPAMMKPMLML, uint PJMBHGEABBN)
	{
		KAFBGFFKCBA kAFBGFFKCBA = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NDEJJOKFJNM(PJMBHGEABBN, out AGABAINNCEO);
		FEPFKAGJCAB = 0u;
		if (AGABAINNCEO >= 0)
		{
			FEPFKAGJCAB = kAFBGFFKCBA.OGBHEEJGMBK;
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NKEGLMEHJNH(FEPFKAGJCAB, AGABAINNCEO, JMIBAFKJDJF: false);
		}
		AODFIJKINIM aODFIJKINIM = Singleton<LMAIIFAKIDH>.Instance.PFCIHPPDEOL.get_Item(PJMBHGEABBN);
		if (aODFIJKINIM != null)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.FLONJOAHHBM(aODFIJKINIM);
			Vector3 oPADFCOKLIM = KDLJBOAALLO(GPAMMKPMLML);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.MGEFHHJIPGP(oPADFCOKLIM);
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NDNOLLAODDM(HAGLNLAFGNA: true);
		}
		return true;
	}

	public void HJLOFIINCIN(Vector3 GPAMMKPMLML)
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NDNOLLAODDM(HAGLNLAFGNA: true);
		Vector3 oPADFCOKLIM = KDLJBOAALLO(GPAMMKPMLML);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.MGEFHHJIPGP(oPADFCOKLIM);
	}

	public Vector3 KDLJBOAALLO(Vector3 OPADFCOKLIM)
	{
		if (Physics.RaycastNonAlloc(KPADMDOFCMJ.ScreenPointToRay(OPADFCOKLIM), BLPLCHDGCKA, 100f, 1 << KBEBLHEANKM.EPIMNDFOBJG) == 0)
		{
			return Vector3.zero;
		}
		return BLPLCHDGCKA[0].point;
	}
}
