namespace COSXML.Model.CI
{
	public sealed class CreateDocPreviewRequest : ObjectRequest
	{
		public class CommonOptions
		{
			public bool IsShowTopArea { get; set; }

			public bool IsShowHeader { get; set; }

			public string Language { get; set; }

			public bool isBrowserViewFullscreen { get; set; }

			public bool isIframeViewFullscreen { get; set; }
		}

		public class WordOptions
		{
			public bool isShowDocMap { get; set; }

			public bool isBestScale { get; set; }
		}

		public class PdfOptions
		{
			public bool isShowComment { get; set; }

			public bool isInSafeMode { get; set; }

			public bool isShowBottomStatusBar { get; set; }
		}

		public class PptOptions
		{
			public bool isShowBottomStatusBar { get; set; }
		}

		public class CommanBars
		{
			public string cmbId { get; set; }

			public Attributes attributes { get; set; }
		}

		public class Attributes
		{
			public bool visible { get; set; }

			public bool enable { get; set; }
		}

		public class HtmlParams
		{
			public CommonOptions CommonOptions { get; set; }

			public WordOptions WordOptions { get; set; }

			public PdfOptions PdfOptions { get; set; }

			public PptOptions PptOptions { get; set; }

			public CommanBars CommanBars { get; set; }
		}

		private int signExpired;

		public CreateDocPreviewRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "GET";
			queryParameters.Add("ci-process", "doc-preview");
			queryParameters.Add("dstType", "html");
		}

		public void SetSrcType(string srcType)
		{
			queryParameters.Add("srcType", srcType);
		}

		public void SetCopyable(string copyable)
		{
			queryParameters.Add("copyable", copyable);
		}

		public void SetHtmlParams(string htmlParams)
		{
			queryParameters.Add("htmlParams", htmlParams);
		}

		public void SetHtmlWaterword(string htmlwaterword)
		{
			queryParameters.Add("htmlwaterword", htmlwaterword);
		}

		public void SetHtmlFillstyle(string htmlfillstyle)
		{
			queryParameters.Add("htmlfillstyle", htmlfillstyle);
		}

		public void SetHtmlFront(string htmlfront)
		{
			queryParameters.Add("htmlfront", htmlfront);
		}

		public void SetHtmlRotate(string htmlrotate)
		{
			queryParameters.Add("htmlrotate", htmlrotate);
		}

		public void SetHtmlHorizontal(string htmlhorizontal)
		{
			queryParameters.Add("htmlhorizontal", htmlhorizontal);
		}

		public void SetHtmlVertical(string htmlvertical)
		{
			queryParameters.Add("htmlvertical", htmlvertical);
		}

		public void SetHtmlTitle(string htmltitle)
		{
			queryParameters.Add("htmltitle", htmltitle);
		}

		public void SetSignExpired(int signExpired)
		{
			signExpired = this.signExpired;
		}

		public int GetSignExpired()
		{
			return signExpired;
		}
	}
}
