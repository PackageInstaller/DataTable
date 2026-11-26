using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI.PetDuel;

public class ModulePetNotify : UIModule
{
	private const string PET_NAME = "petName";

	private const string PET_ICON = "petIcon";

	private LTextMeshProUGUIBinderWrap<string> m_petName;

	private LImageBinderWrap<string> m_petIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_petName = new LTextMeshProUGUIBinderWrap<string>("petName", bind);
		m_petIcon = new LImageBinderWrap<string>("petIcon", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void SetPet(int configId, ulong guid = 0uL, bool isPlayer = true, ulong souPetGuid = 0uL)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
		uint petSpecial = GetPetSpecial(guid, isPlayer, souPetGuid);
		string petTalkIcon = data.GetPetTalkIcon((int)petSpecial);
		m_petIcon.Value = petTalkIcon;
		string text = null;
		if (souPetGuid != 0L)
		{
			text = AzurWorld.KiboDuelSystemMgr.GetPetNameByGuid(souPetGuid, isPlayer);
		}
		m_petName.Value = (string.IsNullOrEmpty(text) ? data.GetName((int)petSpecial) : text);
	}

	public void SetSkill(ulong guid, int petConfigId, int skillId, bool isPlayer = true)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		TDSkill data2 = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
		uint petSpecial = GetPetSpecial(guid, isPlayer, 0uL);
		string kiboBoxCardIcon = data.GetKiboBoxCardIcon(4, (int)petSpecial);
		m_petIcon.Value = kiboBoxCardIcon;
		m_petName.Value = data2.name.value;
	}

	private uint GetPetSpecial(ulong guid, bool isPlayer, ulong sourcePetGuid = 0uL)
	{
		if (guid == 0L && sourcePetGuid == 0L)
		{
			return 0u;
		}
		if (sourcePetGuid == 0L && guid != 0L)
		{
			sourcePetGuid = GetSourcePetGuidByEntityUuid(guid);
		}
		ulong id = ((sourcePetGuid != 0L) ? sourcePetGuid : guid);
		PetData pet = StoreManager.GetStore<KiBoDuelStore>().GetPet(id);
		if ((pet == null) & isPlayer)
		{
			pet = StoreManager.GetStore<PetStore>().GetPet(id);
		}
		return pet?.IsSpecialPet() ?? 0;
	}

	private static ulong GetSourcePetGuidByEntityUuid(ulong entityUuid)
	{
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(entityUuid);
		if (aliveEntityByUUID == null || !aliveEntityByUUID.IsValid())
		{
			return 0uL;
		}
		return aliveEntityByUUID.GetEntity<AliveEntity>()?.data.source_pet_guid ?? 0;
	}
}
