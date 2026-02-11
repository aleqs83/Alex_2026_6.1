using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unit4.CollectionsLib;
using Unit4.BinTreeCanvasLib;
using Unit4.BinTreeUtilsLib;
using System.Runtime.InteropServices.WindowsRuntime;

namespace Alex_2026_6._1
{
    internal class Program
    {
        public static bool IsLeaf(BinNode<int> bt)
        {

            if (bt.GetLeft() == null && bt.GetRight() == null)
            {
                return true;
            }
            return false;
        }

        public static int CountLeafs(BinNode<int> bt)
        {
            if (bt == null) { return 0; }
            if (IsLeaf(bt)) { return 1; }
            else
            {
                return CountLeafs(bt.GetLeft()) + CountLeafs(bt.GetRight());
            }

        }
        public static int NumNodes(BinNode<int> bt)
        {
            if (bt == null)
            {
                return 0;
            }
            else
            {
                return NumNodes(bt.GetLeft()) + NumNodes(bt.GetRight()) + 1;
            }
        }
        public static int SumNodes(BinNode<int> bt)
        {
            if (bt == null)
            {
                return 0;
            }
            else
            {
                return SumNodes(bt.GetLeft()) + SumNodes(bt.GetRight());
            }
        }

        public static bool IsBinNodesTheSame(BinNode<int> bt1, BinNode<int> bt2)
        {
            if (bt1 == null && bt2 == null)
            {
                return true;
            }
            else if (bt1 == null || bt2 == null)
            {
                return false;
            }
            else
            {
                if (IsLeaf(bt1) == IsLeaf(bt2))
                {
                    return true;
                }
            }
            return false;
        }
        static bool TheSame(BinNode<int> bt1, BinNode<int> bt2)
        {
            if (bt1 == null && bt2 == null)
            {
                return true;
            }
            else if (bt1 == null || bt2 == null)
            {
                return false;
            }
            else
            {
                if (IsLeaf(bt1) == IsLeaf(bt2))
                {
                    return true;
                }
            }
            if(TheSame(bt1, bt2))
            {
                return true;
            }
            return false;
        }
        public static int Minimum(int num1, int num2)
        {
            if(num1 < num2)
            {
                return num1;

            }
            else if(num1 == num2)
            {
                return num1;
            }
            return num2;
        }
        public static  int SmallestNumInTree(BinNode<int>T)
        {
            if(IsLeaf(T))
            {
                return T.GetValue();
            }
            else if(T.GetRight() == null)
            {
                return Minimum(T.GetValue(), T.GetLeft().GetValue());
            }
            else if (T.GetLeft() == null)
            {
                return Minimum(T.GetValue(), T.GetRight().GetValue());
            }
            else
            {
              //  שורש                  //             //     //  הקטן מבין שמאל וימין
                return Minimum(T.GetValue(), Minimum( T.GetRight().GetValue(), T.GetLeft().GetValue()));
            }
        }
        public static int Maximum(int num1, int num2)
        {
            if (num1 > num2)
            {
                return num1;

            }
            else if (num1 == num2)
            {
                return num1;
            }
            return num2;
        }
        public static int highesttNumInTree(BinNode<int> T)
        {
            if (IsLeaf(T))
            {
                return T.GetValue();
            }
            else if (T.GetRight() == null)
            {
                return Maximum(T.GetValue(), T.GetLeft().GetValue());
            }
            else if (T.GetLeft() == null)
            {
                return Maximum(T.GetValue(), T.GetRight().GetValue());
            }
            else
            {
                //  שורש                  //             //     //  הקטן מבין שמאל וימין
                return Maximum(T.GetValue(), Maximum(T.GetRight().GetValue(), T.GetLeft().GetValue()));
            }
        }
        static bool Found(BinNode<int> T,int a)
        {
            if (T == null)
            {
                return false;
            }
            int x = T.GetValue();                   
            if(x ==a)
            {
                return true;
            }
            return Found(T.GetRight(), a)||Found(T.GetLeft(),a);
        }
        static bool Descendant(BinNode<int> T,int x,int y)
        {
            if (T == null)
            {
                return false;
            }
            int x1 = T.GetValue();
            if (x1 ==x)
            {
                return Found(T.GetRight(), y)||Found(T.GetLeft(),y);
            }
            else
            {
                return Descendant(T.GetRight(), x, y)||Descendant(T.GetLeft(),x,y);
            }
        }



        static void Main(string[] args)
        {
        }
    }
}
