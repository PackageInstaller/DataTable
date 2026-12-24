namespace GameDevWare.Dynamic.Expressions.Properties
{
	public static class Resources
	{
		private static readonly string[] supportedLanguages = new string[1] { "en" };

		[ThreadStatic]
		private static int currentLanguageIdx;

		public static string[] SupportedLanguages => (string[])supportedLanguages.Clone();

		public static string CurrentLanguage
		{
			get
			{
				return supportedLanguages[currentLanguageIdx];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				int num = Array.IndexOf(supportedLanguages, value);
				if (num < 0)
				{
					throw new ArgumentException("Unsupported language '" + value + "'.", "value");
				}
				currentLanguageIdx = num;
			}
		}

		public static Dictionary<string, string> All => new Dictionary<string, string>(58)
		{
			{ "EXCEPTION_PARSER_INVALIDCHILDCOUNTOFNODE", EXCEPTION_PARSER_INVALIDCHILDCOUNTOFNODE },
			{ "EXCEPTION_BIND_UNABLETOINVOKENONDELEG", EXCEPTION_BIND_UNABLETOINVOKENONDELEG },
			{ "EXCEPTION_COMPIL_NOCONVERTIONBETWEENTYPES", EXCEPTION_COMPIL_NOCONVERTIONBETWEENTYPES },
			{ "EXCEPTION_BOUNDEXPR_CANTCONVERTARG", EXCEPTION_BOUNDEXPR_CANTCONVERTARG },
			{ "EXCEPTION_BIND_UNABLETORESOLVEMEMBERONTYPE", EXCEPTION_BIND_UNABLETORESOLVEMEMBERONTYPE },
			{ "EXCEPTION_COMPIL_NOBINARYOPONTYPE", EXCEPTION_COMPIL_NOBINARYOPONTYPE },
			{ "EXCEPTION_BIND_UNABLETORESOLVETYPE", EXCEPTION_BIND_UNABLETORESOLVETYPE },
			{ "EXCEPTION_BIND_TOOMANYARGUMENTS", EXCEPTION_BIND_TOOMANYARGUMENTS },
			{ "EXCEPTION_COMPIL_UNKNOWNEXPRTYPE", EXCEPTION_COMPIL_UNKNOWNEXPRTYPE },
			{ "EXCEPTION_PARSER_COLONISEXPRECTED", EXCEPTION_PARSER_COLONISEXPRECTED },
			{ "EXCEPTION_BIND_UNABLETOAPPLYNULLCONDITIONALOPERATORONTYPEREF", EXCEPTION_BIND_UNABLETOAPPLYNULLCONDITIONALOPERATORONTYPEREF },
			{ "EXCEPTION_BIND_UNABLETOBINDCONSTRUCTOR", EXCEPTION_BIND_UNABLETOBINDCONSTRUCTOR },
			{ "EXCEPTION_BIND_UNABLEREMAPPARAMETERSCOUNTMISMATCH", EXCEPTION_BIND_UNABLEREMAPPARAMETERSCOUNTMISMATCH },
			{ "EXCEPTION_PARSER_TERNARYOPREQOPERAND", EXCEPTION_PARSER_TERNARYOPREQOPERAND },
			{ "EXCEPTION_BIND_INVALIDLAMBDAARGUMENTS", EXCEPTION_BIND_INVALIDLAMBDAARGUMENTS },
			{ "EXCEPTION_BIND_CLOSEDDELEGATETYPEISEXPECTED", EXCEPTION_BIND_CLOSEDDELEGATETYPEISEXPECTED },
			{ "EXCEPTION_BIND_UNABLETORESOLVENAME", EXCEPTION_BIND_UNABLETORESOLVENAME },
			{ "EXCEPTION_BIND_VALIDDELEGATETYPEISEXPECTED", EXCEPTION_BIND_VALIDDELEGATETYPEISEXPECTED },
			{ "EXCEPTION_BOUNDEXPR_WRONGNUMPARAMS", EXCEPTION_BOUNDEXPR_WRONGNUMPARAMS },
			{ "EXCEPTION_PARSER_OPREQUIRESOPERAND", EXCEPTION_PARSER_OPREQUIRESOPERAND },
			{ "EXCEPTION_BIND_UNABLETOCREATEEXPRWITHPARAMS", EXCEPTION_BIND_UNABLETOCREATEEXPRWITHPARAMS },
			{ "EXCEPTION_PARSER_BINARYOPREQOPERAND", EXCEPTION_PARSER_BINARYOPREQOPERAND },
			{ "EXCEPTION_PARSER_UNARYOPREQOPERAND", EXCEPTION_PARSER_UNARYOPREQOPERAND },
			{ "EXCEPTION_STRINGUTILS_UNEXPECTEDESCAPESEQ", EXCEPTION_STRINGUTILS_UNEXPECTEDESCAPESEQ },
			{ "EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEBUILDINGTREE", EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEBUILDINGTREE },
			{ "EXCEPTION_COMPIL_UNKNOWNBINARYEXPRTYPE", EXCEPTION_COMPIL_UNKNOWNBINARYEXPRTYPE },
			{ "EXCEPTION_BIND_UNABLETOBINDDELEG", EXCEPTION_BIND_UNABLETOBINDDELEG },
			{ "EXCEPTION_PARSER_OPREQUIRESSECONDOPERAND", EXCEPTION_PARSER_OPREQUIRESSECONDOPERAND },
			{ "EXCEPTION_PARSER_TYPENAMEEXPECTED", EXCEPTION_PARSER_TYPENAMEEXPECTED },
			{ "EXCEPTION_UNBOUNDEXPR_TYPESDOESNTMATCHNAMES", EXCEPTION_UNBOUNDEXPR_TYPESDOESNTMATCHNAMES },
			{ "EXCEPTION_PARSER_INVALIDCHILDTYPESOFNODE", EXCEPTION_PARSER_INVALIDCHILDTYPESOFNODE },
			{ "EXCEPTION_BIND_FAILEDTOBIND", EXCEPTION_BIND_FAILEDTOBIND },
			{ "EXCEPTION_COMPIL_ONLYFUNCLAMBDASISSUPPORTED", EXCEPTION_COMPIL_ONLYFUNCLAMBDASISSUPPORTED },
			{ "EXCEPTION_BIND_UNABLETORESOLVETYPEMULTIPLE", EXCEPTION_BIND_UNABLETORESOLVETYPEMULTIPLE },
			{ "EXCEPTION_COMPIL_UNKNOWNUNARYEXPRTYPE", EXCEPTION_COMPIL_UNKNOWNUNARYEXPRTYPE },
			{ "EXCEPTION_COMPIL_NOUNARYOPONTYPE", EXCEPTION_COMPIL_NOUNARYOPONTYPE },
			{ "EXCEPTION_BOUNDEXPR_BODYRESULTDOESNTMATCHRESULTTYPE", EXCEPTION_BOUNDEXPR_BODYRESULTDOESNTMATCHRESULTTYPE },
			{ "EXCEPTION_BIND_INVALIDCONSTANTEXPRESSION", EXCEPTION_BIND_INVALIDCONSTANTEXPRESSION },
			{ "EXCEPTION_UNBOUNDEXPR_DUPLICATEPARAMNAME", EXCEPTION_UNBOUNDEXPR_DUPLICATEPARAMNAME },
			{ "EXCEPTION_PARSER_UNEXPECTEDTOKEN", EXCEPTION_PARSER_UNEXPECTEDTOKEN },
			{ "EXCEPTION_UNBOUNDEXPR_INVALIDPARAMCOUNT", EXCEPTION_UNBOUNDEXPR_INVALIDPARAMCOUNT },
			{ "EXCEPTION_LIST_LISTISEMPTY", EXCEPTION_LIST_LISTISEMPTY },
			{ "EXCEPTION_BOUNDEXPR_WRONGPARAMETERTYPE", EXCEPTION_BOUNDEXPR_WRONGPARAMETERTYPE },
			{ "EXCEPTION_BIND_MISSINGATTRONNODE", EXCEPTION_BIND_MISSINGATTRONNODE },
			{ "EXCEPTION_BIND_UNKNOWNEXPRTYPE", EXCEPTION_BIND_UNKNOWNEXPRTYPE },
			{ "EXCEPTION_BIND_INVALIDCHARLITERAL", EXCEPTION_BIND_INVALIDCHARLITERAL },
			{ "EXCEPTION_PARSER_EXPRESSIONISEMPTY", EXCEPTION_PARSER_EXPRESSIONISEMPTY },
			{ "EXCEPTION_BIND_RENDERFAILED", EXCEPTION_BIND_RENDERFAILED },
			{ "EXCEPTION_BOUNDEXPR_ARGSDOESNTMATCHPARAMS", EXCEPTION_BOUNDEXPR_ARGSDOESNTMATCHPARAMS },
			{ "EXCEPTION_BIND_MISSINGORWRONGARGUMENT", EXCEPTION_BIND_MISSINGORWRONGARGUMENT },
			{ "EXCEPTION_BIND_UNABLETOBINDCALL", EXCEPTION_BIND_UNABLETOBINDCALL },
			{ "EXCEPTION_PARSER_UNEXPECTEDTOKENTYPE", EXCEPTION_PARSER_UNEXPECTEDTOKENTYPE },
			{ "EXCEPTION_BIND_FAILEDTOBINDGENERICARGUMENTSTOTYPE", EXCEPTION_BIND_FAILEDTOBINDGENERICARGUMENTSTOTYPE },
			{ "EXCEPTION_BIND_MISSINGMETHODPARAMETER", EXCEPTION_BIND_MISSINGMETHODPARAMETER },
			{ "EXCEPTION_BIND_UNABLETOBINDINDEXER", EXCEPTION_BIND_UNABLETOBINDINDEXER },
			{ "EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEOTHEREXPECTED", EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEOTHEREXPECTED },
			{ "EXCEPTION_TOKENIZER_INVALIDCHARLITERAL", EXCEPTION_TOKENIZER_INVALIDCHARLITERAL },
			{ "EXCEPTION_TOKENIZER_UNEXPECTEDSYMBOL", EXCEPTION_TOKENIZER_UNEXPECTEDSYMBOL }
		};

		public static string EXCEPTION_PARSER_INVALIDCHILDCOUNTOFNODE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "An invalid children count '{1}' of node '{0}' while {2} is expected.";
				}
				return "EXCEPTION_PARSER_INVALIDCHILDCOUNTOFNODE";
			}
		}

		public static string EXCEPTION_BIND_UNABLETOINVOKENONDELEG
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to invoke non-delegate type '{0}'.";
				}
				return "EXCEPTION_BIND_UNABLETOINVOKENONDELEG";
			}
		}

		public static string EXCEPTION_COMPIL_NOCONVERTIONBETWEENTYPES
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "No conversion operation is defined from '{0}' to '{1}'.";
				}
				return "EXCEPTION_COMPIL_NOCONVERTIONBETWEENTYPES";
			}
		}

		public static string EXCEPTION_BOUNDEXPR_CANTCONVERTARG
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Can't convert argument '{0}' ('{2}') to required type '{1}'.";
				}
				return "EXCEPTION_BOUNDEXPR_CANTCONVERTARG";
			}
		}

		public static string EXCEPTION_BIND_UNABLETORESOLVEMEMBERONTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to find public member with name '{0}' on '{1}' type.";
				}
				return "EXCEPTION_BIND_UNABLETORESOLVEMEMBERONTYPE";
			}
		}

		public static string EXCEPTION_COMPIL_NOBINARYOPONTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "No binary operation '{0}' is defined on type '{1}'.";
				}
				return "EXCEPTION_COMPIL_NOBINARYOPONTYPE";
			}
		}

		public static string EXCEPTION_BIND_UNABLETORESOLVETYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to resolve type '{0}'.";
				}
				return "EXCEPTION_BIND_UNABLETORESOLVETYPE";
			}
		}

		public static string EXCEPTION_BIND_TOOMANYARGUMENTS
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Too many arguments. Maximum number of supported arguments '{0}'.";
				}
				return "EXCEPTION_BIND_TOOMANYARGUMENTS";
			}
		}

		public static string EXCEPTION_COMPIL_UNKNOWNEXPRTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unknown expression type {0}.";
				}
				return "EXCEPTION_COMPIL_UNKNOWNEXPRTYPE";
			}
		}

		public static string EXCEPTION_PARSER_COLONISEXPRECTED
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "A colon ':' symbol is expected in conditional '?' expression.";
				}
				return "EXCEPTION_PARSER_COLONISEXPRECTED";
			}
		}

		public static string EXCEPTION_BIND_UNABLETOAPPLYNULLCONDITIONALOPERATORONTYPEREF
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to apply null-conditional operator on type '{0}'.";
				}
				return "EXCEPTION_BIND_UNABLETOAPPLYNULLCONDITIONALOPERATORONTYPEREF";
			}
		}

		public static string EXCEPTION_BIND_UNABLETOBINDCONSTRUCTOR
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to find constructor on type '{0}' accepting specified arguments.";
				}
				return "EXCEPTION_BIND_UNABLETOBINDCONSTRUCTOR";
			}
		}

		public static string EXCEPTION_BIND_UNABLEREMAPPARAMETERSCOUNTMISMATCH
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to remap expression's parameters with lamda syntax. Parameters count mismatch.";
				}
				return "EXCEPTION_BIND_UNABLEREMAPPARAMETERSCOUNTMISMATCH";
			}
		}

		public static string EXCEPTION_PARSER_TERNARYOPREQOPERAND
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "A ternary operation requires three parameters.";
				}
				return "EXCEPTION_PARSER_TERNARYOPREQOPERAND";
			}
		}

		public static string EXCEPTION_BIND_INVALIDLAMBDAARGUMENTS
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Invalid argument types or count for lambda of type '{0}'.";
				}
				return "EXCEPTION_BIND_INVALIDLAMBDAARGUMENTS";
			}
		}

		public static string EXCEPTION_BIND_CLOSEDDELEGATETYPEISEXPECTED
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Invalid lambda type '{0}'. A closed delegate type is expected in lambda type declaration.";
				}
				return "EXCEPTION_BIND_CLOSEDDELEGATETYPEISEXPECTED";
			}
		}

		public static string EXCEPTION_BIND_UNABLETORESOLVENAME
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to resolve '{0}'. There is no formal parameter with this name.";
				}
				return "EXCEPTION_BIND_UNABLETORESOLVENAME";
			}
		}

		public static string EXCEPTION_BIND_VALIDDELEGATETYPEISEXPECTED
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Invalid lambda type '{0}'. A valid delegate type should be specified in lambda type declaration.";
				}
				return "EXCEPTION_BIND_VALIDDELEGATETYPEISEXPECTED";
			}
		}

		public static string EXCEPTION_BOUNDEXPR_WRONGNUMPARAMS
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Wrong number of parameters. Make sure parameter count matches expression's signature.";
				}
				return "EXCEPTION_BOUNDEXPR_WRONGNUMPARAMS";
			}
		}

		public static string EXCEPTION_PARSER_OPREQUIRESOPERAND
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "A '{0}' operator requires an operand.";
				}
				return "EXCEPTION_PARSER_OPREQUIRESOPERAND";
			}
		}

		public static string EXCEPTION_BIND_UNABLETOCREATEEXPRWITHPARAMS
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to create '{0}' expression with these '{1}' parameters.";
				}
				return "EXCEPTION_BIND_UNABLETOCREATEEXPRWITHPARAMS";
			}
		}

		public static string EXCEPTION_PARSER_BINARYOPREQOPERAND
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "A binary operation requires two parameters.";
				}
				return "EXCEPTION_PARSER_BINARYOPREQOPERAND";
			}
		}

		public static string EXCEPTION_PARSER_UNARYOPREQOPERAND
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "An unary operation requires one parameter.";
				}
				return "EXCEPTION_PARSER_UNARYOPREQOPERAND";
			}
		}

		public static string EXCEPTION_STRINGUTILS_UNEXPECTEDESCAPESEQ
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unknown escape sequence '{0}'.";
				}
				return "EXCEPTION_STRINGUTILS_UNEXPECTEDESCAPESEQ";
			}
		}

		public static string EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEBUILDINGTREE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unexpected parser node met '{0}' while building expression tree.";
				}
				return "EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEBUILDINGTREE";
			}
		}

		public static string EXCEPTION_COMPIL_UNKNOWNBINARYEXPRTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unknown binary expression type '{0}'.";
				}
				return "EXCEPTION_COMPIL_UNKNOWNBINARYEXPRTYPE";
			}
		}

		public static string EXCEPTION_BIND_UNABLETOBINDDELEG
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to invoke delegate {0}({1}) with specified arguments.";
				}
				return "EXCEPTION_BIND_UNABLETOBINDDELEG";
			}
		}

		public static string EXCEPTION_PARSER_OPREQUIRESSECONDOPERAND
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "A '{0}' operator requires a second operand.";
				}
				return "EXCEPTION_PARSER_OPREQUIRESSECONDOPERAND";
			}
		}

		public static string EXCEPTION_PARSER_TYPENAMEEXPECTED
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "A type name is expected.";
				}
				return "EXCEPTION_PARSER_TYPENAMEEXPECTED";
			}
		}

		public static string EXCEPTION_UNBOUNDEXPR_TYPESDOESNTMATCHNAMES
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Length of types array doesn't match length of names array.";
				}
				return "EXCEPTION_UNBOUNDEXPR_TYPESDOESNTMATCHNAMES";
			}
		}

		public static string EXCEPTION_PARSER_INVALIDCHILDTYPESOFNODE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "An invalid type of children nodes '{1}' of node '{0}' while '{2}' is expected.";
				}
				return "EXCEPTION_PARSER_INVALIDCHILDTYPESOFNODE";
			}
		}

		public static string EXCEPTION_BIND_FAILEDTOBIND
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "An error occured while trying to build '{0}' expression: {1}";
				}
				return "EXCEPTION_BIND_FAILEDTOBIND";
			}
		}

		public static string EXCEPTION_COMPIL_ONLYFUNCLAMBDASISSUPPORTED
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Only System.Func<> lambda types are supported.";
				}
				return "EXCEPTION_COMPIL_ONLYFUNCLAMBDASISSUPPORTED";
			}
		}

		public static string EXCEPTION_BIND_UNABLETORESOLVETYPEMULTIPLE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to resolve type '{0}'. Can't choose from: '{1}'.";
				}
				return "EXCEPTION_BIND_UNABLETORESOLVETYPEMULTIPLE";
			}
		}

		public static string EXCEPTION_COMPIL_UNKNOWNUNARYEXPRTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unknown unary expression type '{0}'.";
				}
				return "EXCEPTION_COMPIL_UNKNOWNUNARYEXPRTYPE";
			}
		}

		public static string EXCEPTION_COMPIL_NOUNARYOPONTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "No unary operation '{0}' is defined on type '{1}'.";
				}
				return "EXCEPTION_COMPIL_NOUNARYOPONTYPE";
			}
		}

		public static string EXCEPTION_BOUNDEXPR_BODYRESULTDOESNTMATCHRESULTTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Body's result type doesn't match expression's result type.";
				}
				return "EXCEPTION_BOUNDEXPR_BODYRESULTDOESNTMATCHRESULTTYPE";
			}
		}

		public static string EXCEPTION_BIND_INVALIDCONSTANTEXPRESSION
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Can't convert constant of type '{0}' to literal representation.";
				}
				return "EXCEPTION_BIND_INVALIDCONSTANTEXPRESSION";
			}
		}

		public static string EXCEPTION_UNBOUNDEXPR_DUPLICATEPARAMNAME
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Duplicate parameter name '{0}'.";
				}
				return "EXCEPTION_UNBOUNDEXPR_DUPLICATEPARAMNAME";
			}
		}

		public static string EXCEPTION_PARSER_UNEXPECTEDTOKEN
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unexpected token '{0}' in current context.";
				}
				return "EXCEPTION_PARSER_UNEXPECTEDTOKEN";
			}
		}

		public static string EXCEPTION_UNBOUNDEXPR_INVALIDPARAMCOUNT
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Invalid parameters count.";
				}
				return "EXCEPTION_UNBOUNDEXPR_INVALIDPARAMCOUNT";
			}
		}

		public static string EXCEPTION_LIST_LISTISEMPTY
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "List is empty.";
				}
				return "EXCEPTION_LIST_LISTISEMPTY";
			}
		}

		public static string EXCEPTION_BOUNDEXPR_WRONGPARAMETERTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "One of parameters has invalid type. Make sure parameter types matches expression's signature.";
				}
				return "EXCEPTION_BOUNDEXPR_WRONGPARAMETERTYPE";
			}
		}

		public static string EXCEPTION_BIND_MISSINGATTRONNODE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Missing or wrong '{0}' attribute on one of expression nodes.";
				}
				return "EXCEPTION_BIND_MISSINGATTRONNODE";
			}
		}

		public static string EXCEPTION_BIND_UNKNOWNEXPRTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unknown expression type '{0}'.";
				}
				return "EXCEPTION_BIND_UNKNOWNEXPRTYPE";
			}
		}

		public static string EXCEPTION_BIND_INVALIDCHARLITERAL
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Invalid char literal '{0}'. It should be one character length.";
				}
				return "EXCEPTION_BIND_INVALIDCHARLITERAL";
			}
		}

		public static string EXCEPTION_PARSER_EXPRESSIONISEMPTY
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Expression is empty";
				}
				return "EXCEPTION_PARSER_EXPRESSIONISEMPTY";
			}
		}

		public static string EXCEPTION_BIND_RENDERFAILED
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "An error occured while trying to render '{0}' expression: {1}";
				}
				return "EXCEPTION_BIND_RENDERFAILED";
			}
		}

		public static string EXCEPTION_BOUNDEXPR_ARGSDOESNTMATCHPARAMS
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Count of passed arguments doesn't match parameters count.";
				}
				return "EXCEPTION_BOUNDEXPR_ARGSDOESNTMATCHPARAMS";
			}
		}

		public static string EXCEPTION_BIND_MISSINGORWRONGARGUMENT
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Missing or wrong '{0}' argument.";
				}
				return "EXCEPTION_BIND_MISSINGORWRONGARGUMENT";
			}
		}

		public static string EXCEPTION_BIND_UNABLETOBINDCALL
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to find method '{0}' on type '{1}' accepting {2} arguments.";
				}
				return "EXCEPTION_BIND_UNABLETOBINDCALL";
			}
		}

		public static string EXCEPTION_PARSER_UNEXPECTEDTOKENTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unexpected token type '{0}'.";
				}
				return "EXCEPTION_PARSER_UNEXPECTEDTOKENTYPE";
			}
		}

		public static string EXCEPTION_BIND_FAILEDTOBINDGENERICARGUMENTSTOTYPE
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Failed to bind generic arguments '{0}' to type '{1}'.";
				}
				return "EXCEPTION_BIND_FAILEDTOBINDGENERICARGUMENTSTOTYPE";
			}
		}

		public static string EXCEPTION_BIND_MISSINGMETHODPARAMETER
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Missing required method/indexer '{0}' parameter.";
				}
				return "EXCEPTION_BIND_MISSINGMETHODPARAMETER";
			}
		}

		public static string EXCEPTION_BIND_UNABLETOBINDINDEXER
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unable to find indexing property on type '{0}' accepting specified arguments.";
				}
				return "EXCEPTION_BIND_UNABLETOBINDINDEXER";
			}
		}

		public static string EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEOTHEREXPECTED
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "A one of these '{0}' tokens are expected.";
				}
				return "EXCEPTION_PARSER_UNEXPECTEDTOKENWHILEOTHEREXPECTED";
			}
		}

		public static string EXCEPTION_TOKENIZER_INVALIDCHARLITERAL
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Invalid char literal.";
				}
				return "EXCEPTION_TOKENIZER_INVALIDCHARLITERAL";
			}
		}

		public static string EXCEPTION_TOKENIZER_UNEXPECTEDSYMBOL
		{
			get
			{
				if (currentLanguageIdx == 0)
				{
					return "Unexpected symbol '{0}'.";
				}
				return "EXCEPTION_TOKENIZER_UNEXPECTEDSYMBOL";
			}
		}
	}
}
