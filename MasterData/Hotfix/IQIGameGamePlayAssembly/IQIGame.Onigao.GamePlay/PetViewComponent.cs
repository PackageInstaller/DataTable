using CfgTable;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class PetViewComponent : TComponent
{
	public UnitView unit;

	public int petID;

	private string _petName;

	private bool _isShowPet;

	protected override void OnDispose()
	{
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}

	public void Initialize(int petID)
	{
		if (petID != 0)
		{
			this.petID = petID;
			CfgPet cfgPet = TableCenter.pet.Get(petID);
			if (cfgPet != null)
			{
				_petName = cfgPet.BattleEntityAsset;
			}
		}
	}

	public async UniTask ShowPet()
	{
		if (!string.IsNullOrEmpty(_petName))
		{
			await unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).Morph(_petName, 1);
			_isShowPet = true;
		}
	}

	public async UniTask HidePet()
	{
		if (_isShowPet)
		{
			await unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).RemoveMorph(_petName);
			_isShowPet = false;
		}
	}
}
