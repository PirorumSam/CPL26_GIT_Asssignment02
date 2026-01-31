using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPL26_Assignment_02
{
	public enum SIGN
	{
		PLUS,
		MINUS,
		MULTIPLY,
		DIVIDE
	}
	public class Calculator
	{
		public Double calculate(SIGN sign, Double arg1, Double arg2)
		{
            switch (sign)
            {
                case SIGN.MULTIPLY:
                    return arg1 * arg2;
                default:
                    break;
            }
            return 0d;
            switch (sign)
            {
                case SIGN.PLUS:
                    return arg1 + arg2;
                default:
                    break;
            }
            return 0d;
		}
	}
}
