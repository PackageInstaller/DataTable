namespace VGame.ModelView.UniScript.Timeline
{
	public interface IAnimatedParameterModel
	{
		bool ForceStepMode();

		int RequiredCurvesCount();

		object ConvertToObject(params float[] floats);

		float[] ConvertToFloats(object value);

		string GetKeyLabel(params float[] floats);

		void SetDirect(object target, MemberInfo info, params float[] floats);

		float[] GetDirect(object target, MemberInfo info);
	}
}
