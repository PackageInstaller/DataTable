using UnityEngine;

public class SlideShowGamepadBinder : MonoBehaviour
{
	[SerializeField]
	private SlideShowHelper helper;

	[SerializeField]
	private NDLPBGGFIIO.HACJFDKDGEB gamepadAction;

	[SerializeField]
	private GFPSHintContainer hintContainer;

	[SerializeField]
	private GFPSHintContainer gotoHintContainer;

	[SerializeField]
	private HIDInputBindPage bindPage;

	private void ECMMBMCDIJK(HIDInputActionBinding PEGKPGKABMP)
	{
		helper?.JKIJBDPKCMC();
	}

	private void NELHIKKPHIG()
	{
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.LDEPLOLALMC(gamepadAction);
		hIDInputActionBinding.bindingAction = KOMKEFDIANP.Callback;
		hIDInputActionBinding.ActionTrigger = ECMMBMCDIJK;
		hIDInputActionBinding.BindVisible = true;
		hIDInputActionBinding.hintBindMode = COJLGEKFFDO.Direct;
		hIDInputActionBinding.uiComp = hintContainer;
		bindPage.GHKHDLBECFP(hIDInputActionBinding);
	}

	private void POECOMIOPLK(HIDInputActionBinding PEGKPGKABMP)
	{
		helper?.HMIOCFLAIGE();
	}

	public SlideShowGamepadBinder()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void EJFMBGJAEAG()
	{
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.LDEPLOLALMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit);
		hIDInputActionBinding.bindingAction = KOMKEFDIANP.Callback;
		hIDInputActionBinding.ActionTrigger = POECOMIOPLK;
		hIDInputActionBinding.BindVisible = true;
		hIDInputActionBinding.hintBindMode = COJLGEKFFDO.Direct;
		hIDInputActionBinding.uiComp = gotoHintContainer;
		bindPage.GHKHDLBECFP(hIDInputActionBinding);
	}

	private void Awake()
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			NELHIKKPHIG();
			EJFMBGJAEAG();
		}
	}
}
