[ModifierID("Round")]
public class RoundModifier : ProceduralImageModifier
{
	public override Vector4 CalculateRadius(Rect imageRect)
	{
		if (WrappersManagerImpl.IsPatched(17))
		{
			return WrappersManagerImpl.GetPatch(17).__Gen_Wrap_5(this, imageRect);
		}
		float num = Mathf.Min(imageRect.width, imageRect.height) * 0.5f;
		return new Vector4(num, num, num, num);
	}
}
