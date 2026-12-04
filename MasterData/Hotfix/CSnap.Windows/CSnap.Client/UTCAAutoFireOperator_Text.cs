using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAAutoFireOperator_Text : IUTCAMonoOperator<UTCAShowAutoFireParam>, IUTCAMonoOperatorBase, IResetable, IUTCARequestData
{
	public GameObject[] Normal;

	public GameObject[] Fire;

	public UTCAWeaponBaseDataCollection WeaponDataCollection;

	public void RequestProgressDataCollection(UTCAController controller)
	{
		WeaponDataCollection = controller.RequestProgressDataCollection<UTCAWeaponBaseDataCollection>();
	}

	public void Init()
	{
		AimHelperDataComponent aimHelperDataComponent = WeaponDataCollection.world?.GetSingletonComponent<AimHelperDataComponent>();
		if (aimHelperDataComponent != null)
		{
			EAutoFireType autoFireTypeFinal = aimHelperDataComponent.GetAutoFireTypeFinal();
			SetAutoFire(autoFireTypeFinal);
		}
	}

	private void SetAutoFire(EAutoFireType isAutoFire)
	{
		switch (isAutoFire)
		{
		case EAutoFireType.Enable:
		{
			GameObject[] fire = Fire;
			for (int i = 0; i < fire.Length; i++)
			{
				fire[i].SetActive(value: true);
			}
			fire = Normal;
			for (int i = 0; i < fire.Length; i++)
			{
				fire[i].SetActive(value: false);
			}
			break;
		}
		case EAutoFireType.Disable:
		{
			GameObject[] fire = Fire;
			for (int i = 0; i < fire.Length; i++)
			{
				fire[i].SetActive(value: false);
			}
			fire = Normal;
			for (int i = 0; i < fire.Length; i++)
			{
				fire[i].SetActive(value: true);
			}
			break;
		}
		}
	}

	public void OperateMono(UTCAShowAutoFireParam param)
	{
		SetAutoFire(param.isAutoFire);
	}

	public void Dispose()
	{
		WeaponDataCollection = null;
		Normal = null;
		Fire = null;
	}

	public void Reset()
	{
	}
}
