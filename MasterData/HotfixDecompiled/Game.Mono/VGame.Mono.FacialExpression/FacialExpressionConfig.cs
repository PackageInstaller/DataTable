namespace VGame.Mono.FacialExpression
{
	[CreateAssetMenu(fileName = "FacialExpressionConfig", menuName = "VGame/Animation/FacialExpressionConfig", order = 3)]
	public class FacialExpressionConfig : SerializedScriptableObject
	{
		public Dictionary<string, StyleExpressionData> Expressions = new Dictionary<string, StyleExpressionData>();

		public StyleExpressionData GetExpression(string id)
		{
			return Expressions.GetValueOrDefault(id);
		}
	}
}
