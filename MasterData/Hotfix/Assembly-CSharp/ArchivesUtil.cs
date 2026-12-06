using UnityEngine;
using UnityEngine.EventSystems;

public class ArchivesUtil : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Animator anim;

	private int DCNCKLOKFJM;

	public bool canRotate;

	public int animLayer = 1;

	public float animLenghTime = 2f;

	private float CFGDIJHGEJP;

	private void Update()
	{
		if (canRotate && DCNCKLOKFJM == 1)
		{
			CFGDIJHGEJP += Time.deltaTime;
			if (CFGDIJHGEJP > animLenghTime)
			{
				anim.ResetTrigger("CD_Rotation");
				anim.ResetTrigger("CD_Rotation_Stop");
				anim.SetTrigger("CD_Rotation_Stop");
				DCNCKLOKFJM = 0;
				CFGDIJHGEJP = 0f;
			}
		}
	}

	public void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		if (canRotate && DCNCKLOKFJM == 0 && !anim.GetCurrentAnimatorStateInfo(animLayer).IsName("CD_Rotation"))
		{
			anim.ResetTrigger("CD_Rotation");
			anim.ResetTrigger("CD_Rotation_Stop");
			anim.SetTrigger("CD_Rotation");
		}
	}

	public void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		if (canRotate)
		{
			DCNCKLOKFJM = 1;
		}
	}
}
