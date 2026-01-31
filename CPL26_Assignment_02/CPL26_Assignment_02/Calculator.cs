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
                case SIGN.DIVIDE:
                    if (arg2 == 0) return 0;
                    return arg1 / arg2;
                default:
                    break;
            }
            return 0d;
		}
	}
}
