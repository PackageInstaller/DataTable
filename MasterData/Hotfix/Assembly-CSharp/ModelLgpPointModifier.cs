using Framework.Model;
using UnityEngine;

public class ModelLgpPointModifier : MonoBehaviour
{
	public PIMILFHPNJI LgpType;

	public Transform LgpTrans;

	public void FEPIFGODLBC(bool BLBDDKGNCCP = false, ModelLgpBehaviour IEELGIJIDAL = null)
	{
		if (IEELGIJIDAL == null)
		{
			ModelLgpBehaviour[] componentsInParent = GetComponentsInParent<ModelLgpBehaviour>(includeInactive: true);
			IEELGIJIDAL = ((componentsInParent.Length != 0) ? componentsInParent[0] : null);
		}
		if (IEELGIJIDAL == null)
		{
			Debug.LogError("无法找到ModelLgpBehaviour脚本！", gameObject);
		}
		else if (!BLBDDKGNCCP && (LgpTrans == null || LgpType == PIMILFHPNJI.None))
		{
			if (LgpTrans == null)
			{
				Debug.LogError("不允许LgpTrans为空，请检查预设是否出错！", gameObject);
			}
			else
			{
				Debug.LogError("LgpType异常，请检查预设是否出错！", gameObject);
			}
		}
		else
		{
			IEELGIJIDAL.DBBPCKNDFMC(LgpType, LgpTrans);
		}
	}

	public ModelLgpPointModifier()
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
}
