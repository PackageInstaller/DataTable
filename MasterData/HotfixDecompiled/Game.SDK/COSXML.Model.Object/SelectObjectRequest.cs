namespace COSXML.Model.Object
{
	public sealed class SelectObjectRequest : ObjectRequest
	{
		private SelectObject selectObject;

		internal OnProgressCallback progressCallback;

		internal string outputFilePath;

		public SelectObjectRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "POST";
			queryParameters.Add("select", null);
			queryParameters.Add("select-type", "2");
			selectObject = new SelectObject();
			selectObject.ExpressionType = "SQL";
		}

		public SelectObjectRequest OutputToFile(string filePath)
		{
			outputFilePath = filePath;
			return this;
		}

		public SelectObjectRequest SetExpression(string expression)
		{
			selectObject.Expression = expression;
			return this;
		}

		public SelectObjectRequest SetExpressionType(string expressionType)
		{
			selectObject.ExpressionType = expressionType;
			return this;
		}

		public SelectObjectRequest SetInputFormat(ObjectSelectionFormat inputFormat)
		{
			selectObject.InputFormat = inputFormat;
			return this;
		}

		public SelectObjectRequest SetOutputFormat(ObjectSelectionFormat outputFormat)
		{
			selectObject.OutputFormat = outputFormat;
			return this;
		}

		public SelectObjectRequest SetCosProgressCallback(OnProgressCallback progressCallback)
		{
			this.progressCallback = progressCallback;
			return this;
		}

		public override void CheckParameters()
		{
			base.CheckParameters();
			if (selectObject.Expression == null)
			{
				throw new CosClientException(10000, "expression is null");
			}
			if (selectObject.InputFormat == null)
			{
				throw new CosClientException(10000, "inputFormat is null");
			}
			if (selectObject.OutputFormat == null)
			{
				throw new CosClientException(10000, "outputFormat is null");
			}
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(selectObject);
		}
	}
}
